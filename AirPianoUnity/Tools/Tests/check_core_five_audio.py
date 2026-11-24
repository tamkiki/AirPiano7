"""Audit actual Unity recordings: amplitude and the first melody pitch."""
from pathlib import Path
import wave,json,math,csv
import numpy as np
from scipy.signal import resample_poly
ROOT=Path(__file__).resolve().parents[2]
expected=json.loads((ROOT/'Assets/Music/Resources/Scores/expected.json').read_text())['songs']
rows=[]
for song in expected:
 path=ROOT/'Reports/Logs/Audio/CoreFive'/(song['id']+'-arranged.wav')
 with wave.open(str(path),'rb') as f:
  rate=f.getframerate();channels=f.getnchannels();assert f.getsampwidth()==2
  raw=np.frombuffer(f.readframes(f.getnframes()),'<i2').astype(float)/32768
  peak=float(np.max(np.abs(raw)));data=raw.reshape(-1,channels).mean(axis=1)
 assert .001<peak<.99
 expected_hz=440*2**((song['pitches'][0]-9)/12)
 gcd=math.gcd(rate,96000);data=resample_poly(data,96000//gcd,rate//gcd);rate=96000
 rms=np.sqrt(np.convolve(data*data,np.ones(96)/96,'same'));onset=int(np.argmax(rms>max(float(rms.max())*.015,.00003)))
 estimates=[]
 for second in [.16,.23,.30,.37,.44]:
  start=onset+round(second*rate);x=data[start:start+16384];x=x-np.mean(x)
  lo=math.floor(rate/(expected_hz*1.04));hi=math.ceil(rate/(expected_hz*.96));lags=np.arange(lo-1,hi+2)
  corr=[]
  for lag in lags:
   a=x[:-lag];b=x[lag:];corr.append(np.dot(a,b)/max(1e-12,math.sqrt(np.dot(a,a)*np.dot(b,b))))
  j=1+int(np.argmax(corr[1:-1]));den=corr[j-1]-2*corr[j]+corr[j+1]
  shift=.5*(corr[j-1]-corr[j+1])/den if abs(den)>1e-12 else 0
  estimates.append(rate/(lags[j]+np.clip(shift,-.8,.8)))
 hz=float(np.exp(np.median(np.log(estimates))));cents=1200*math.log2(hz/expected_hz)
 assert abs(cents)<10,(song['id'],cents)
 rows.append(dict(song=song['id'],peak=peak,expected_hz=expected_hz,measured_hz=hz,error_cents=cents))
 print(song['id'],'peak',round(peak,4),'pitch error',round(cents,2),'cents')
with (ROOT/'Reports/Logs/Audio/CoreFive/pitch-audit.csv').open('w',newline='') as f:
 w=csv.DictWriter(f,fieldnames=rows[0].keys());w.writeheader();w.writerows(rows)
print('CORE_FIVE_ACTUAL_AUDIO_PASS')
