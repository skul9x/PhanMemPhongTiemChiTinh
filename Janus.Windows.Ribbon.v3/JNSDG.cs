using System;
using System.Drawing;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000017 RID: 23
	internal class JNSDG
	{
		// Token: 0x06000430 RID: 1072 RVA: 0x00012AFC File Offset: 0x00010CFC
		public JNSDG(Color[] colors)
		{
			long ticks = DateTime.Now.Ticks;
			this.bd = colors[95];
			this.be = colors[96];
			this.bi = colors[100];
			this.bj = colors[101];
			this.bn = colors[105];
			this.bo = colors[106];
			this.bt = colors[111];
			this.bu = colors[112];
			this.bv = colors[113];
			this.bw = colors[114];
			this.bx = colors[115];
			this.bp = colors[107];
			this.bq = colors[108];
			this.br = colors[109];
			this.bs = colors[110];
			this.aR = colors[83];
			this.bk = colors[102];
			this.bl = colors[103];
			this.bm = colors[104];
			this.bf = colors[97];
			this.bg = colors[98];
			this.bh = colors[99];
			this.bz = colors[117];
			this.by = colors[116];
			this.aQ = colors[82];
			this.z = colors[14];
			this.bA = colors[118];
			this.bB = colors[119];
			this.bF = colors[123];
			this.bG = colors[124];
			this.bL = colors[129];
			this.bM = colors[130];
			this.bI = colors[126];
			this.bJ = colors[127];
			this.bK = colors[128];
			this.bN = colors[131];
			this.bC = colors[120];
			this.bD = colors[121];
			this.bE = colors[122];
			this.bR = colors[135];
			this.bS = colors[136];
			this.bO = colors[132];
			this.bP = colors[133];
			this.bQ = colors[134];
			this.bT = colors[137];
			this.bH = colors[125];
			this.aE = colors[70];
			this.aF = colors[71];
			this.aG = colors[72];
			this.aJ = colors[75];
			this.aK = colors[76];
			this.aL = colors[77];
			this.aM = colors[78];
			this.aH = colors[73];
			this.aI = colors[74];
			this.aN = colors[79];
			this.aO = colors[80];
			this.aS = colors[84];
			this.aT = colors[85];
			this.aY = colors[90];
			this.aZ = colors[91];
			this.ba = colors[92];
			this.bb = colors[93];
			this.bc = colors[94];
			this.aU = colors[86];
			this.aV = colors[87];
			this.aW = colors[88];
			this.aX = colors[89];
			this.aP = colors[81];
			this.cO = colors[175];
			this.cP = colors[176];
			this.cQ = colors[177];
			this.cR = colors[178];
			this.cS = colors[179];
			this.cT = colors[180];
			this.cU = colors[181];
			this.cV = colors[182];
			this.cW = colors[183];
			this.cX = colors[184];
			this.cY = colors[185];
			this.aw = colors[62];
			this.ax = colors[63];
			this.ay = colors[64];
			this.az = colors[65];
			this.bV = colors[139];
			this.bU = colors[138];
			this.D = colors[17];
			this.F = colors[19];
			this.E = colors[18];
			this.ap = colors[55];
			this.aq = colors[56];
			this.an = colors[53];
			this.ao = colors[54];
			this.au = colors[60];
			this.av = colors[61];
			this.cg = colors[149];
			this.ce = colors[148];
			this.cj = colors[152];
			this.ck = colors[153];
			this.ch = colors[150];
			this.ci = colors[151];
			this.ar = colors[57];
			this.at = colors[59];
			this.@as = colors[58];
			this.bY = colors[142];
			this.bZ = colors[143];
			this.cc = colors[146];
			this.cd = colors[147];
			this.ca = colors[144];
			this.cb = colors[145];
			this.bW = colors[140];
			this.bX = colors[141];
			this.ae = colors[45];
			this.af = colors[46];
			this.ag = colors[201];
			this.ac = colors[43];
			this.ad = colors[44];
			this.n = colors[2];
			this.aA = colors[66];
			this.aB = colors[67];
			this.aC = colors[68];
			this.aD = colors[69];
			this.cu = colors[159];
			this.cv = colors[160];
			this.ct = colors[158];
			this.m = colors[1];
			this.l = colors[0];
			this.r = colors[6];
			this.q = colors[5];
			this.o = colors[3];
			this.p = colors[4];
			this.ai = colors[48];
			this.aj = colors[49];
			this.ah = colors[47];
			this.s = colors[7];
			this.t = colors[8];
			this.u = colors[9];
			this.v = colors[10];
			this.w = colors[11];
			this.B = colors[16];
			this.I = colors[22];
			this.J = colors[23];
			this.S = colors[32];
			this.T = colors[33];
			this.K = colors[24];
			this.L = colors[25];
			this.U = colors[34];
			this.V = colors[35];
			this.O = colors[28];
			this.P = colors[29];
			this.Q = colors[30];
			this.R = colors[31];
			this.M = colors[26];
			this.N = colors[27];
			this.W = colors[36];
			this.X = colors[37];
			this.aa = colors[41];
			this.ab = colors[42];
			this.Y = colors[39];
			this.Z = colors[40];
			this.G = colors[20];
			this.H = colors[21];
			this.ak = colors[50];
			this.al = colors[51];
			this.am = colors[52];
			this.cq = colors[155];
			this.cr = colors[156];
			this.cs = colors[157];
			this.cp = colors[154];
			this.cx = colors[250];
			this.cy = colors[251];
			this.cz = colors[252];
			this.cw = colors[249];
			this.cB = colors[254];
			this.cC = colors[255];
			this.cD = colors[256];
			this.cA = colors[253];
			this.y = colors[13];
			this.A = colors[15];
			this.x = colors[12];
			this.cF = colors[161];
			this.cE = colors[163];
			this.cl = colors[164];
			this.cm = colors[165];
			this.cn = colors[166];
			this.cG = colors[167];
			this.co = colors[191];
			this.cH = colors[168];
			this.cI = colors[169];
			this.cJ = colors[170];
			this.cK = colors[171];
			this.cL = colors[172];
			this.cM = colors[173];
			this.cN = colors[174];
			this.C = colors[190];
			this.cZ = colors[186];
			this.da = colors[189];
			this.db = colors[188];
			this.dc = colors[189];
			this.dd = colors[196];
			this.de = colors[197];
			this.df = colors[198];
			this.dg = colors[199];
			this.dh = colors[200];
			this.di = colors[193];
			this.dj = colors[194];
			this.dk = colors[195];
			this.dl = colors[192];
			this.dn = colors[162];
			this.dm = colors[203];
			this.cf = colors[204];
			this.@do = colors[205];
			this.dp = colors[206];
			this.ds = colors[209];
			this.dt = colors[210];
			this.dq = colors[207];
			this.dr = colors[208];
			this.du = colors[211];
			this.dv = colors[212];
			this.dw = colors[213];
			this.dx = colors[214];
			this.dy = colors[215];
			this.dz = colors[216];
			this.dA = colors[217];
			this.dB = colors[218];
			this.dC = colors[219];
			this.dP = colors[227];
			this.dQ = colors[228];
			this.dR = colors[229];
			this.dJ = colors[221];
			this.dS = colors[230];
			this.dT = colors[231];
			this.dN = colors[225];
			this.dO = colors[226];
			this.dI = colors[220];
			this.dK = colors[222];
			this.dL = colors[223];
			this.dM = colors[224];
			this.eb = colors[239];
			this.ec = colors[240];
			this.ed = colors[241];
			this.dV = colors[233];
			this.ee = colors[242];
			this.ef = colors[243];
			this.dZ = colors[237];
			this.ea = colors[238];
			this.dU = colors[232];
			this.dW = colors[234];
			this.dX = colors[235];
			this.dY = colors[236];
			this.dD = colors[244];
			this.dE = colors[245];
			this.dF = colors[246];
			this.dG = colors[247];
			this.dH = colors[248];
			this.eg = colors[257];
			this.ei = colors[258];
			this.eh = colors[259];
			this.e = colors[260];
			this.a = colors[261];
			this.b = colors[262];
			this.c = colors[263];
			this.d = colors[264];
			this.f = colors[265];
			this.g = colors[266];
			this.h = colors[267];
			this.i = colors[268];
			this.j = colors[269];
			this.k = colors[270];
		}

		// Token: 0x04000150 RID: 336
		public Color a;

		// Token: 0x04000151 RID: 337
		public Color b;

		// Token: 0x04000152 RID: 338
		public Color c;

		// Token: 0x04000153 RID: 339
		public Color d;

		// Token: 0x04000154 RID: 340
		public Color e;

		// Token: 0x04000155 RID: 341
		public Color f;

		// Token: 0x04000156 RID: 342
		public Color g;

		// Token: 0x04000157 RID: 343
		public Color h;

		// Token: 0x04000158 RID: 344
		public Color i;

		// Token: 0x04000159 RID: 345
		public Color j;

		// Token: 0x0400015A RID: 346
		public Color k;

		// Token: 0x0400015B RID: 347
		public Color l;

		// Token: 0x0400015C RID: 348
		public Color m;

		// Token: 0x0400015D RID: 349
		public Color n;

		// Token: 0x0400015E RID: 350
		public Color o;

		// Token: 0x0400015F RID: 351
		public Color p;

		// Token: 0x04000160 RID: 352
		public Color q;

		// Token: 0x04000161 RID: 353
		public Color r;

		// Token: 0x04000162 RID: 354
		public Color s;

		// Token: 0x04000163 RID: 355
		public Color t;

		// Token: 0x04000164 RID: 356
		public Color u;

		// Token: 0x04000165 RID: 357
		public Color v;

		// Token: 0x04000166 RID: 358
		public Color w;

		// Token: 0x04000167 RID: 359
		public Color x;

		// Token: 0x04000168 RID: 360
		public Color y;

		// Token: 0x04000169 RID: 361
		public Color z;

		// Token: 0x0400016A RID: 362
		public Color A;

		// Token: 0x0400016B RID: 363
		public Color B;

		// Token: 0x0400016C RID: 364
		public Color C;

		// Token: 0x0400016D RID: 365
		public Color D;

		// Token: 0x0400016E RID: 366
		public Color E;

		// Token: 0x0400016F RID: 367
		public Color F;

		// Token: 0x04000170 RID: 368
		public Color G;

		// Token: 0x04000171 RID: 369
		public Color H;

		// Token: 0x04000172 RID: 370
		public Color I;

		// Token: 0x04000173 RID: 371
		public Color J;

		// Token: 0x04000174 RID: 372
		public Color K;

		// Token: 0x04000175 RID: 373
		public Color L;

		// Token: 0x04000176 RID: 374
		public Color M;

		// Token: 0x04000177 RID: 375
		public Color N;

		// Token: 0x04000178 RID: 376
		public Color O;

		// Token: 0x04000179 RID: 377
		public Color P;

		// Token: 0x0400017A RID: 378
		public Color Q;

		// Token: 0x0400017B RID: 379
		public Color R;

		// Token: 0x0400017C RID: 380
		public Color S;

		// Token: 0x0400017D RID: 381
		public Color T;

		// Token: 0x0400017E RID: 382
		public Color U;

		// Token: 0x0400017F RID: 383
		public Color V;

		// Token: 0x04000180 RID: 384
		public Color W;

		// Token: 0x04000181 RID: 385
		public Color X;

		// Token: 0x04000182 RID: 386
		public Color Y;

		// Token: 0x04000183 RID: 387
		public Color Z;

		// Token: 0x04000184 RID: 388
		public Color aa;

		// Token: 0x04000185 RID: 389
		public Color ab;

		// Token: 0x04000186 RID: 390
		public Color ac;

		// Token: 0x04000187 RID: 391
		public Color ad;

		// Token: 0x04000188 RID: 392
		public Color ae;

		// Token: 0x04000189 RID: 393
		public Color af;

		// Token: 0x0400018A RID: 394
		public Color ag;

		// Token: 0x0400018B RID: 395
		public Color ah;

		// Token: 0x0400018C RID: 396
		public Color ai;

		// Token: 0x0400018D RID: 397
		public Color aj;

		// Token: 0x0400018E RID: 398
		public Color ak;

		// Token: 0x0400018F RID: 399
		public Color al;

		// Token: 0x04000190 RID: 400
		public Color am;

		// Token: 0x04000191 RID: 401
		public Color an;

		// Token: 0x04000192 RID: 402
		public Color ao;

		// Token: 0x04000193 RID: 403
		public Color ap;

		// Token: 0x04000194 RID: 404
		public Color aq;

		// Token: 0x04000195 RID: 405
		public Color ar;

		// Token: 0x04000196 RID: 406
		public Color @as;

		// Token: 0x04000197 RID: 407
		public Color at;

		// Token: 0x04000198 RID: 408
		public Color au;

		// Token: 0x04000199 RID: 409
		public Color av;

		// Token: 0x0400019A RID: 410
		public Color aw;

		// Token: 0x0400019B RID: 411
		public Color ax;

		// Token: 0x0400019C RID: 412
		public Color ay;

		// Token: 0x0400019D RID: 413
		public Color az;

		// Token: 0x0400019E RID: 414
		public Color aA;

		// Token: 0x0400019F RID: 415
		public Color aB;

		// Token: 0x040001A0 RID: 416
		public Color aC;

		// Token: 0x040001A1 RID: 417
		public Color aD;

		// Token: 0x040001A2 RID: 418
		public Color aE;

		// Token: 0x040001A3 RID: 419
		public Color aF;

		// Token: 0x040001A4 RID: 420
		public Color aG;

		// Token: 0x040001A5 RID: 421
		public Color aH;

		// Token: 0x040001A6 RID: 422
		public Color aI;

		// Token: 0x040001A7 RID: 423
		public Color aJ;

		// Token: 0x040001A8 RID: 424
		public Color aK;

		// Token: 0x040001A9 RID: 425
		public Color aL;

		// Token: 0x040001AA RID: 426
		public Color aM;

		// Token: 0x040001AB RID: 427
		public Color aN;

		// Token: 0x040001AC RID: 428
		public Color aO;

		// Token: 0x040001AD RID: 429
		public Color aP;

		// Token: 0x040001AE RID: 430
		public Color aQ;

		// Token: 0x040001AF RID: 431
		public Color aR;

		// Token: 0x040001B0 RID: 432
		public Color aS;

		// Token: 0x040001B1 RID: 433
		public Color aT;

		// Token: 0x040001B2 RID: 434
		public Color aU;

		// Token: 0x040001B3 RID: 435
		public Color aV;

		// Token: 0x040001B4 RID: 436
		public Color aW;

		// Token: 0x040001B5 RID: 437
		public Color aX;

		// Token: 0x040001B6 RID: 438
		public Color aY;

		// Token: 0x040001B7 RID: 439
		public Color aZ;

		// Token: 0x040001B8 RID: 440
		public Color ba;

		// Token: 0x040001B9 RID: 441
		public Color bb;

		// Token: 0x040001BA RID: 442
		public Color bc;

		// Token: 0x040001BB RID: 443
		public Color bd;

		// Token: 0x040001BC RID: 444
		public Color be;

		// Token: 0x040001BD RID: 445
		public Color bf;

		// Token: 0x040001BE RID: 446
		public Color bg;

		// Token: 0x040001BF RID: 447
		public Color bh;

		// Token: 0x040001C0 RID: 448
		public Color bi;

		// Token: 0x040001C1 RID: 449
		public Color bj;

		// Token: 0x040001C2 RID: 450
		public Color bk;

		// Token: 0x040001C3 RID: 451
		public Color bl;

		// Token: 0x040001C4 RID: 452
		public Color bm;

		// Token: 0x040001C5 RID: 453
		public Color bn;

		// Token: 0x040001C6 RID: 454
		public Color bo;

		// Token: 0x040001C7 RID: 455
		public Color bp;

		// Token: 0x040001C8 RID: 456
		public Color bq;

		// Token: 0x040001C9 RID: 457
		public Color br;

		// Token: 0x040001CA RID: 458
		public Color bs;

		// Token: 0x040001CB RID: 459
		public Color bt;

		// Token: 0x040001CC RID: 460
		public Color bu;

		// Token: 0x040001CD RID: 461
		public Color bv;

		// Token: 0x040001CE RID: 462
		public Color bw;

		// Token: 0x040001CF RID: 463
		public Color bx;

		// Token: 0x040001D0 RID: 464
		public Color by;

		// Token: 0x040001D1 RID: 465
		public Color bz;

		// Token: 0x040001D2 RID: 466
		public Color bA;

		// Token: 0x040001D3 RID: 467
		public Color bB;

		// Token: 0x040001D4 RID: 468
		public Color bC;

		// Token: 0x040001D5 RID: 469
		public Color bD;

		// Token: 0x040001D6 RID: 470
		public Color bE;

		// Token: 0x040001D7 RID: 471
		public Color bF;

		// Token: 0x040001D8 RID: 472
		public Color bG;

		// Token: 0x040001D9 RID: 473
		public Color bH;

		// Token: 0x040001DA RID: 474
		public Color bI;

		// Token: 0x040001DB RID: 475
		public Color bJ;

		// Token: 0x040001DC RID: 476
		public Color bK;

		// Token: 0x040001DD RID: 477
		public Color bL;

		// Token: 0x040001DE RID: 478
		public Color bM;

		// Token: 0x040001DF RID: 479
		public Color bN;

		// Token: 0x040001E0 RID: 480
		public Color bO;

		// Token: 0x040001E1 RID: 481
		public Color bP;

		// Token: 0x040001E2 RID: 482
		public Color bQ;

		// Token: 0x040001E3 RID: 483
		public Color bR;

		// Token: 0x040001E4 RID: 484
		public Color bS;

		// Token: 0x040001E5 RID: 485
		public Color bT;

		// Token: 0x040001E6 RID: 486
		public Color bU;

		// Token: 0x040001E7 RID: 487
		public Color bV;

		// Token: 0x040001E8 RID: 488
		public Color bW;

		// Token: 0x040001E9 RID: 489
		public Color bX;

		// Token: 0x040001EA RID: 490
		public Color bY;

		// Token: 0x040001EB RID: 491
		public Color bZ;

		// Token: 0x040001EC RID: 492
		public Color ca;

		// Token: 0x040001ED RID: 493
		public Color cb;

		// Token: 0x040001EE RID: 494
		public Color cc;

		// Token: 0x040001EF RID: 495
		public Color cd;

		// Token: 0x040001F0 RID: 496
		public Color ce;

		// Token: 0x040001F1 RID: 497
		public Color cf;

		// Token: 0x040001F2 RID: 498
		public Color cg;

		// Token: 0x040001F3 RID: 499
		public Color ch;

		// Token: 0x040001F4 RID: 500
		public Color ci;

		// Token: 0x040001F5 RID: 501
		public Color cj;

		// Token: 0x040001F6 RID: 502
		public Color ck;

		// Token: 0x040001F7 RID: 503
		public Color cl;

		// Token: 0x040001F8 RID: 504
		public Color cm;

		// Token: 0x040001F9 RID: 505
		public Color cn;

		// Token: 0x040001FA RID: 506
		public Color co;

		// Token: 0x040001FB RID: 507
		public Color cp;

		// Token: 0x040001FC RID: 508
		public Color cq;

		// Token: 0x040001FD RID: 509
		public Color cr;

		// Token: 0x040001FE RID: 510
		public Color cs;

		// Token: 0x040001FF RID: 511
		public Color ct;

		// Token: 0x04000200 RID: 512
		public Color cu;

		// Token: 0x04000201 RID: 513
		public Color cv;

		// Token: 0x04000202 RID: 514
		public Color cw;

		// Token: 0x04000203 RID: 515
		public Color cx;

		// Token: 0x04000204 RID: 516
		public Color cy;

		// Token: 0x04000205 RID: 517
		public Color cz;

		// Token: 0x04000206 RID: 518
		public Color cA;

		// Token: 0x04000207 RID: 519
		public Color cB;

		// Token: 0x04000208 RID: 520
		public Color cC;

		// Token: 0x04000209 RID: 521
		public Color cD;

		// Token: 0x0400020A RID: 522
		public Color cE;

		// Token: 0x0400020B RID: 523
		public Color cF;

		// Token: 0x0400020C RID: 524
		public Color cG;

		// Token: 0x0400020D RID: 525
		public Color cH;

		// Token: 0x0400020E RID: 526
		public Color cI;

		// Token: 0x0400020F RID: 527
		public Color cJ;

		// Token: 0x04000210 RID: 528
		public Color cK;

		// Token: 0x04000211 RID: 529
		public Color cL;

		// Token: 0x04000212 RID: 530
		public Color cM;

		// Token: 0x04000213 RID: 531
		public Color cN;

		// Token: 0x04000214 RID: 532
		public Color cO;

		// Token: 0x04000215 RID: 533
		public Color cP;

		// Token: 0x04000216 RID: 534
		public Color cQ;

		// Token: 0x04000217 RID: 535
		public Color cR;

		// Token: 0x04000218 RID: 536
		public Color cS;

		// Token: 0x04000219 RID: 537
		public Color cT;

		// Token: 0x0400021A RID: 538
		public Color cU;

		// Token: 0x0400021B RID: 539
		public Color cV;

		// Token: 0x0400021C RID: 540
		public Color cW;

		// Token: 0x0400021D RID: 541
		public Color cX;

		// Token: 0x0400021E RID: 542
		public Color cY;

		// Token: 0x0400021F RID: 543
		public Color cZ;

		// Token: 0x04000220 RID: 544
		public Color da;

		// Token: 0x04000221 RID: 545
		public Color db;

		// Token: 0x04000222 RID: 546
		public Color dc;

		// Token: 0x04000223 RID: 547
		public Color dd;

		// Token: 0x04000224 RID: 548
		public Color de;

		// Token: 0x04000225 RID: 549
		public Color df;

		// Token: 0x04000226 RID: 550
		public Color dg;

		// Token: 0x04000227 RID: 551
		public Color dh;

		// Token: 0x04000228 RID: 552
		public Color di;

		// Token: 0x04000229 RID: 553
		public Color dj;

		// Token: 0x0400022A RID: 554
		public Color dk;

		// Token: 0x0400022B RID: 555
		public Color dl;

		// Token: 0x0400022C RID: 556
		public Color dm;

		// Token: 0x0400022D RID: 557
		public Color dn;

		// Token: 0x0400022E RID: 558
		public Color @do;

		// Token: 0x0400022F RID: 559
		public Color dp;

		// Token: 0x04000230 RID: 560
		public Color dq;

		// Token: 0x04000231 RID: 561
		public Color dr;

		// Token: 0x04000232 RID: 562
		public Color ds;

		// Token: 0x04000233 RID: 563
		public Color dt;

		// Token: 0x04000234 RID: 564
		public Color du;

		// Token: 0x04000235 RID: 565
		public Color dv;

		// Token: 0x04000236 RID: 566
		public Color dw;

		// Token: 0x04000237 RID: 567
		public Color dx;

		// Token: 0x04000238 RID: 568
		public Color dy;

		// Token: 0x04000239 RID: 569
		public Color dz;

		// Token: 0x0400023A RID: 570
		public Color dA;

		// Token: 0x0400023B RID: 571
		public Color dB;

		// Token: 0x0400023C RID: 572
		public Color dC;

		// Token: 0x0400023D RID: 573
		public Color dD;

		// Token: 0x0400023E RID: 574
		public Color dE;

		// Token: 0x0400023F RID: 575
		public Color dF;

		// Token: 0x04000240 RID: 576
		public Color dG;

		// Token: 0x04000241 RID: 577
		public Color dH;

		// Token: 0x04000242 RID: 578
		public Color dI;

		// Token: 0x04000243 RID: 579
		public Color dJ;

		// Token: 0x04000244 RID: 580
		public Color dK;

		// Token: 0x04000245 RID: 581
		public Color dL;

		// Token: 0x04000246 RID: 582
		public Color dM;

		// Token: 0x04000247 RID: 583
		public Color dN;

		// Token: 0x04000248 RID: 584
		public Color dO;

		// Token: 0x04000249 RID: 585
		public Color dP;

		// Token: 0x0400024A RID: 586
		public Color dQ;

		// Token: 0x0400024B RID: 587
		public Color dR;

		// Token: 0x0400024C RID: 588
		public Color dS;

		// Token: 0x0400024D RID: 589
		public Color dT;

		// Token: 0x0400024E RID: 590
		public Color dU;

		// Token: 0x0400024F RID: 591
		public Color dV;

		// Token: 0x04000250 RID: 592
		public Color dW;

		// Token: 0x04000251 RID: 593
		public Color dX;

		// Token: 0x04000252 RID: 594
		public Color dY;

		// Token: 0x04000253 RID: 595
		public Color dZ;

		// Token: 0x04000254 RID: 596
		public Color ea;

		// Token: 0x04000255 RID: 597
		public Color eb;

		// Token: 0x04000256 RID: 598
		public Color ec;

		// Token: 0x04000257 RID: 599
		public Color ed;

		// Token: 0x04000258 RID: 600
		public Color ee;

		// Token: 0x04000259 RID: 601
		public Color ef;

		// Token: 0x0400025A RID: 602
		public Color eg;

		// Token: 0x0400025B RID: 603
		public Color eh;

		// Token: 0x0400025C RID: 604
		public Color ei;
	}
}
