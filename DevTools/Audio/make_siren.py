import numpy as np, soundfile as sf
from scipy.signal import butter, sosfilt
sr=44100; T=7.5; t=np.arange(int(sr*T))/sr
# 1回の「ウ〜〜」：上がる1.3秒、てっぺん0.5秒、下がる2.0秒（日本のパトカーのような長いうなり）
lo,hi=430.0,930.0; up,hold,down=1.3,0.5,2.0; P=up+hold+down
ph=(t+0.3)%P
f=np.where(ph<up, lo+(hi-lo)*np.sin(ph/up*np.pi/2)**1.2,
  np.where(ph<up+hold, hi, hi-(hi-lo)*((ph-up-hold)/down)**0.8))
f*=1+0.004*np.sin(2*np.pi*5.5*t)  # 少しゆらぐ
phase=2*np.pi*np.cumsum(f)/sr
x=sum(np.sin(k*phase)/k**1.1 for k in (1,2,3,4,5,7))  # 角ばった電子音っぽさ
x/=np.max(np.abs(x))
# 遠くの音：高いところを落とす
x=sosfilt(butter(4,1800,'low',fs=sr,output='sos'),x)
x=sosfilt(butter(2,250,'high',fs=sr,output='sos'),x)
# 建物にはね返る響き
ir_t=np.arange(int(sr*1.2))/sr; rng=np.random.default_rng(3)
ir=rng.standard_normal(len(ir_t))*np.exp(-ir_t/0.35); ir[0]=6
wet=np.convolve(x,ir)[:len(x)]; wet/=np.max(np.abs(wet))
y=0.55*x/np.max(np.abs(x))+0.45*wet
# 遠くから近づいてくる（だんだん大きく）、最後は少し消えていく
env=0.15+0.85*np.clip(t/5.5,0,1)**1.6
env*=np.clip((T-t)/1.0,0,1)
y*=env; y=np.concatenate([np.zeros(int(0.05*sr)),y])
y=y/np.max(np.abs(y))*0.8
sf.write('se_siren.wav',np.stack([y,y],1),sr,subtype='PCM_16')
print('ok',len(y)/sr)
