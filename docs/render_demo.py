"""Run on Windows 11 with Python and Pillow. All shown data is fictional."""
from functools import lru_cache
from pathlib import Path
import os
import sys
from PIL import Image, ImageDraw, ImageFont, ImageFilter

ROOT = Path(__file__).resolve().parents[1]
S = 2
im = Image.new("RGB", (2560*S,1440*S), "#ffffff")
d = ImageDraw.Draw(im)
fonts = Path(os.environ["WINDIR"])/"Fonts"
if len(sys.argv) != 2:
    raise SystemExit("Usage: python docs/render_demo.py <local-editor-icon.ico>")
icon = Image.open(sys.argv[1]).convert("RGBA")
ink, grey, rule = "#393d46", "#676d77", "#dedfe3"
white, pale = "#f5f6fa", "#b3b8c9"

def xy(*coords):
    return tuple(round(v*S) for v in coords)

def rect(x,y,w,h,c,r=0,b=None):
    d.rounded_rectangle(xy(x,y,x+w,y+h),r*S,fill=c,outline=b,width=S)

def line(x,y,X,Y,c=rule,w=1):
    d.line(xy(x,y,X,Y),fill=c,width=round(w*S))

@lru_cache(None)
def font(face,size):
    return ImageFont.truetype(str(fonts/face),round(size*S))

def text(x,y,s,size=20,c=ink,f="segoeui.ttf",align="l"):
    if any(ord(k)>255 for k in s) and f in ("segoeui.ttf","seguisb.ttf"):
        f="msyhbd.ttc" if f=="seguisb.ttf" else "msyh.ttc"
    d.text(xy(x,y),s,fill=c,font=font(f,size),anchor=align+"m")

def bold(x,y,s,size=20,c=ink):
    text(x,y,s,size,c,"seguisb.ttf")

def glyph(x,y,g,size=20,c=grey):
    text(x,y,chr(g),size,c,"segmdl2.ttf","m")

def code(x,y,n):
    img=icon.resize(xy(n,n),Image.Resampling.LANCZOS)
    im.paste(img,xy(x-n/2,y-n/2),img)

def folder(x,y,c,bg):
    rect(x,y-9,11,6,c,2)
    rect(x,y-6,23,15,c,3)
    line(x+1,y-3,x+22,y-3,bg,1.5)

def outline(x,y,c):
    rect(x-11,y-7,10,6,c,2)
    rect(x-11,y-5,23,15,None,2,c)
    line(x-10,y-1,x+11,y-1,c,1.5)

def star(x,y):
    from math import sin,cos,pi
    for i in range(12):
        a=i*pi/6
        line(x,y,x+cos(a)*12,y+sin(a)*12,"#d67452",2.5)

projects=[("atlas-web","#86baff"),("orbit-ui","#c6a0fe"),("garden-api","#70d7c1")]
# 184 logical pixels, 150% Windows scaling
rect(0,0,276,1368,"#161820")
for y in (519,525):
    line(18,y,30,y+6,"#8a94ef",2.5)
    line(30,y+6,42,y,"#8a94ef",2.5)
d.polygon([xy(16,512),xy(30,505),xy(44,512),xy(30,519)],fill="#b9c1ff")
bold(54,517,"项目",20,white)
rect(176,499,36,36,"#30354c",10)
glyph(194,517,0xe710,19,"#c3caff")
outline(240,517,pale)
for i,(name,color) in enumerate(projects):
    y=557+77*i
    bg="#303558" if not i else "#21242e"
    rect(11,y,253,63,bg,14,"#8089df" if not i else "#313541")
    folder(25,y+32,color,bg)
    text(59,y+31,name,18,white)
rect(242,585,7,7,"#b6bfff",4)
glyph(30,814,0xe76c,14,pale)
text(50,814,"已归档",18,pale)
rect(224,800,31,28,"#292c37",14)
text(239,814,"2",18,pale,align="m")

# VS Code chrome
rect(276,0,2284,1368,"#e9e9eb",14,"#34343a")
code(305,27,25)
text(342,26,"文件(F)    编辑(E)    选择(S)    查看(V)    转到(G)    运行(R)    …",19)
glyph(917,27,0xe72b)
glyph(962,27,0xe72a)
rect(998,8,891,37,"#f4f4f5",8,"#c9c9cc")
glyph(1023,27,0xe721,16)
text(1044,26,"atlas-web",18,grey)
for x,g in [(2190,0xe8a9),(2232,0xe8a0),(2274,0xe8a1),(2316,0xe8a7),(2383,0xe921),(2451,0xe922),(2520,0xe8bb)]:
    glyph(x,27,g,17)
rect(284,54,412,1265,"#f4f4f5",9)
bold(300,78,"资源管理器",18)
glyph(663,79,0xe712)
glyph(309,123,0xe70d,15)
bold(329,123,"Claude Code: Sessions")
glyph(624,123,0xe710)
glyph(662,123,0xe8b7)

glyph(619,166,0xe71c)
glyph(663,166,0xe721)
line(297,188,683,188)
rect(285,195,410,34,"#e4e7f3")
rect(306,208,9,9,grey,5)
for i,(label,age) in enumerate([("Search notes","2m"),("Keyboard shortcuts","1h"),("Polish empty state","3h"),("Theme tokens","1d")]):
    text(330,212+i*34,label)
    text(674,212+i*34,age,18,grey,align="r")
glyph(309,350,0xe76c,14)
text(329,350,"Archived sessions · 2")
line(296,1045,685,1045)
glyph(309,1069,0xe70d,14)
bold(328,1069,"atlas-web")
for i,n in enumerate(["src","App.tsx","Search.tsx","package.json","README.md"]):
    y=1106+i*34
    glyph(321 if i==0 else 339 if i<3 else 320,y,0xe70d if i==0 else 0xe8a5,15,"#4286b8" if i else grey)
    text(360 if 0<i<3 else 340,y,n)
line(296,1275,684,1275)
glyph(309,1297,0xe76c,14)
bold(328,1297,"时间线",18)

rect(702,54,238,59,"white",10)
rect(702,101,1849,1218,"white",9)
star(728,78)
text(752,78,"Search notes")
glyph(912,78,0xe8bb,15)
star(2413,78)
for i,g in enumerate([0xe8a1,0xe72e,0xe712]): glyph(2450+i*39,78,g,19)
bold(730,129,"Search notes",22)
for i,g in enumerate([0xe734,0xe81c,0xe710]):glyph(2436+42*i,129,g)
line(703,154,2550,154,"#ededee")
rect(2052,175,462,54,"#f2f3f5",22)
text(2077,202,"Add live search to the notes list.",22)
line(738,266,738,395,"#e2e5e9",2)
for i,(act,desc,meta) in enumerate([("Read","App.tsx","84 lines"),("Edit","Search.tsx","+12  -3"),("Bash","npm test","3 passed")]):
    y=271+i*52
    rect(730,y-8,16,16,"white",8)
    rect(733,y-5,10,10,"#269658",5)
    text(760,y,act,21,grey)
    bold(831,y,desc,21)
    text(2480,y,meta,18,grey,align="r")
    glyph(2501,y,0xe76c,13)
text(732,448,"Search now filters the note list as you type. Clearing the search restores all notes.",23)
rect(731,493,1450,172,"#f7f8f9",11,"#e0e3e6")
bold(757,520,"Search.tsx",19,grey)
for i,s in enumerate(["const query = search.trim().toLowerCase();","const matches = notes.filter(note => note.title.toLowerCase().includes(query));"]):
    y=566+i*39
    rect(733,y-20,1446,39,"#e6f7e9")
    text(754,y,"+",22,"#278343","consola.ttf")
    text(795,y,s,22,"#205745","consola.ttf")
bold(732,727,"Test results",25)
for i,(test,result) in enumerate([("Scenario","Result"),("Live search","Passed"),("Clear input","Passed"),("Empty list","Passed")]):
    y=765+i*51
    rect(732,y,594,51,"#f5f6f8" if i==0 else "white",0,rule)
    line(1118,y,1118,y+51)
    text(755,y+25,test,20,ink,"seguisb.ttf" if not i else "segoeui.ttf")
    if i: glyph(1152,y+26,0xe73e,16,"#21844d")
    text(1174 if i else 1142,y+25,result,20,"#21844d" if i else ink)
text(732,1025,"All three tests passed.",22)
rect(730,1183,1792,112,"#ffffff",21,"#d6d7dc")
text(752,1215,"Ask Claude",21,grey)
glyph(760,1267,0xe710)
text(806,1267,"Default (recommended)  High",19,grey)
text(2399,1267,"Auto",19)
rect(2466,1249,37,37,"#fbeae4",10)
glyph(2485,1267,0xe74a,21,"#cc7659")
rect(276,1325,2284,43,"#007acc")
glyph(306,1346,0xe76c,18,white)
text(359,1346,"main*      0 errors     0 warnings",19,white)
star(2300,1346)
bold(2322,1346,"Claude Code",19,white)
glyph(2522,1346,0xea8f,19,white)

# Taskbar and notification area are independent surfaces.
rect(0,1368,2560,72,"#1b1b1c")
line(0,1368,2560,1368,"#484848")
for i in range(4):
    rect(583+i%2*19,1387+i//2*19,17,17,"#40b6fa")
glyph(674,1404,0xe721,28,white)
folder(739,1404,"#ffca58","#925524")
text(779,1404,"Documents",20,white)
rect(960,1374,227,61,"#343437",7)
code(991,1404,36)
text(1025,1404,projects[0][0],21,white)
rect(973,1431,201,4,"#60d5ef",2)
glyph(1233,1404,0xe8a5,29,"#9cdcff")
text(1264,1404,"Notes",20,white)
glyph(1421,1404,0xe774,29,"#62d4dc")
text(1456,1404,"Documentation",20,white)
glyph(2141,1404,0xe70e,17,white)
rect(2174,1375,54,58,"#37373b",7)
code(2201,1404,24)
for x,g in [(2278,0xe701),(2324,0xe767),(2370,0xe83f)]:glyph(x,1404,g,23,white)
text(2512,1391,"10:30",18,white,align="r")
text(2512,1418,"2026/1/12",18,white,align="r")

# 320 logical pixels wide. Align the popup to the active tray icon.
x=2201-240
h=round((92+48*len(projects)+47)*1.5)
y=1368-12-h
shadow=Image.new("L",im.size)
ImageDraw.Draw(shadow).rounded_rectangle(xy(x,y+8,x+480,y+h+8),15*S,fill=65)
im.paste("#000000",(0,0,*im.size),shadow.filter(ImageFilter.GaussianBlur(15*S)))
rect(x,y,480,h,"#222329",14,"#484a55")
code(x+40,y+36,30)
bold(x+67,y+36,"Code 侧栏",20,white)
glyph(x+391,y+36,0xe710,21,pale)
outline(x+439,y+36,pale)
rect(x+21,y+69,438,48,"#34353e",14)
rect(x+26,y+74,214,38,"#515360",10)
text(x+132,y+93,"项目   3",19,white,align="m")
text(x+346,y+93,"已归档   2",19,pale,align="m")
for i,(name,tint) in enumerate(projects):
    cy=y+164+i*72
    rect(x+27,cy-24,48,48,"#383a46",13)
    folder(x+39,cy,tint,"#383a46")
    bold(x+90,cy-11,name,21,white)
    text(x+90,cy+16,"D:\\Projects\\"+name,17,pale)
    if i==0:glyph(x+435,cy,0xe73e,21,"#b3baff")
line(x+1,y+h-70,x+479,y+h-70,"#404149")
rect(x+28,y+h-46,24,20,None,3,pale)
line(x+36,y+h-46,x+36,y+h-26,pale,1.5)
text(x+68,y+h-36,"显示侧栏",19,white)
glyph(x+331,y+h-36,0xe7e8,21,pale)
text(x+356,y+h-36,"全部退出",19,white)
im.resize((2560,1440),Image.Resampling.LANCZOS).save(ROOT/"docs"/"demo.png",dpi=(144,144))
