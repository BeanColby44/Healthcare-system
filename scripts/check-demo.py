import pathlib, subprocess, json, urllib.request, urllib.error, time, os, datetime, shutil
r=pathlib.Path(__file__).resolve().parents[1]
api=r/'src/Healthcare.Api'
env=os.environ.copy()
dotnet=shutil.which('dotnet') or str(r/'.tools/dotnet/dotnet.exe')
(r/'.tools').mkdir(exist_ok=True)
env['DOTNET_CLI_HOME']=str(r/'.tools/cli-home')
def req(path,method='GET',data=None,expected=200):
 body=json.dumps(data).encode() if data is not None else None
 request=urllib.request.Request('http://127.0.0.1:5092'+path,data=body,method=method,headers={'Content-Type':'application/json'})
 try:
  with urllib.request.urlopen(request,timeout=4) as response: status=response.status; raw=response.read().decode()
 except urllib.error.HTTPError as e:status=e.code;raw=e.read().decode()
 assert status==expected,(path,status,expected,raw)
 try:return json.loads(raw)
 except:return raw

def test(n):
 log=open(r/'.tools/server.log','w');p=subprocess.Popen([dotnet,str(api/'bin/Release/net10.0/Healthcare.Api.dll'),'--urls','http://127.0.0.1:5092'],cwd=api,env=env,stdout=log,stderr=log)
 try:
  for _ in range(40):
   try:req('/health');break
   except Exception:time.sleep(.25)
  assert req('/health')=='Healthy';req('/not-found',expected=404)
  if n>=1: assert req('/api/patients')[0]['name']=='Demo Patient'
  if n>=2:req('/api/patients/999',expected=404);req('/api/patients/1')
  if n>=3:
   req('/api/patients','POST',{'name':' '},400);patient=req('/api/patients','POST',{'name':' Test Person '},201);assert patient['name']=='Test Person'
  if n>=4:assert req('/api/patients/2','PUT',{'name':'Changed'})['name']=='Changed'
  if n>=5:req('/api/patients/2','DELETE',expected=204);req('/api/patients/999','DELETE',expected=404)
  if n>=6:assert len(req('/api/doctors'))==2
  if n>=7:req('/api/doctors/999',expected=404);req('/api/doctors/1')
  if n>=8:assert len(req('/api/doctors/search?specialty=Pediatrics'))==1
  if n>=9:assert req('/api/appointments')==[]
  if n>=10:req('/api/appointments/999',expected=404)
  if n>=11:
   booking={'patientId':1,'doctorId':1,'startsAt':(datetime.datetime.now(datetime.timezone.utc)+datetime.timedelta(days=1)).isoformat()}
   req('/api/appointments','POST',{**booking,'patientId':999},400)
   req('/api/appointments','POST',booking,201);req('/api/appointments','POST',booking,409)
   req('/api/patients/1','DELETE',expected=409)
  if n>=12:
   req('/api/appointments/1/cancel','POST');req('/api/appointments/1/cancel','POST',expected=409)
   req('/api/appointments','POST',booking,201)
  if n>=13:req('/api/appointments/2/complete','POST',expected=409)
  if n>=14:assert len(req('/api/patients/1/appointments'))==2
  if n>=15:assert req('/api/summary')['booked']==1
  if n>=16:assert req('/api/clinic')['syntheticDataOnly']
  if n>=17:assert len(req('/api/patients/search?name=demo'))==1
  if n>=18:assert 'Demo Clinic' in req('/index.html')
  if n>=19:assert 'patientForm' in req('/index.html')
  if n>=20:assert 'bookingForm' in req('/index.html')
 finally:p.terminate();p.wait(timeout=10);log.close()

subprocess.run([dotnet,'build',str(r/'Healthcare.slnx'),'--configuration','Release'],cwd=r,env=env,check=True)
test(22)
print('PASS: live clinic API regression checks')
