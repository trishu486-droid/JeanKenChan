import numpy as np, soundfile as sf
from scipy.signal import butter, sosfilt
# ジャケッチの「ピピッ」（洗脳のしるし）。腕時計の2回の電子音に、半音・増4度・わずかなずれを重ねた不協和音。
# 2回目のピッは少しだけ低く、うすく尾を引いて下にずれていく。
sr=44100; T=0.7; t=np.arange(int(sr*T))/sr
base=1975.5
def beep(t0,dur,pitch):
    tt=t-t0; on=(tt>=0)
    bend=np.where(tt>dur,1-0.04*np.clip((tt-dur)/0.35,0,1)**2,1.0)
    x=0
    for r,a in [(1,1.0),(2**(1/12),0.75),(2**(6/12)/2,0.6),(1.003,0.5)]:
        ph=2*np.pi*np.cumsum(np.full_like(t,base*pitch*r)*bend*on)/sr
        x=x+a*(0.5*np.sign(np.sin(ph))+np.sin(ph))
    env=np.where(tt<0,0,np.where(tt<0.003,tt/0.003,np.where(tt<dur,1.0,0.0)))
    return x*env
x=beep(0.0,0.07,1.0)+beep(0.11,0.09,0.985)
# 2回目のあとの、うすい尾
tail_t=t-0.20
x+=np.where(tail_t>0,0.3*np.exp(-np.clip(tail_t,0,None)/0.16),0)*beep(0.20,10,0.985)/1.0*(tail_t>0)
rng=np.random.default_rng(7); gate=np.ones_like(t)
for s in rng.uniform(0.25,0.55,3):
    i=int(s*sr); gate[i:i+int(0.012*sr)]=0.15
y=sosfilt(butter(2,[300,7000],'band',fs=sr,output='sos'),x*gate)
y=y/np.max(np.abs(y))*0.7
f=int(0.01*sr); y[-f:]*=np.linspace(1,0,f)
sf.write('se_jakecchi_beep.wav',np.stack([y,y],1),sr,subtype='PCM_16'); print('ok')
