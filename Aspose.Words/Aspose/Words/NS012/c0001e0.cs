using System;

namespace Aspose.Words.NS012
{
	// Token: 0x02000157 RID: 343
	internal class c0001e0 : c00009f, i000187
	{
		// Token: 0x06000C6F RID: 3183 RVA: 0x00034418 File Offset: 0x00032618
		static c0001e0()
		{
			c0001e0.f00173f.m000063(2030, SectionStart.NewPage);
			c0001e0.f00173f.m000063(2040, false);
			c0001e0.f00173f.m000063(2100, false);
			c0001e0.f00173f.m000063(2340, PageVerticalAlignment.Top);
			c0001e0.f00173f.m000063(2440, enum0001ca.f00094c);
			c0001e0.f00173f.m000063(2450, false);
			c0001e0.f00173f.m000063(2260, 12240);
			c0001e0.f00173f.m000063(2270, 15840);
			c0001e0.f00173f.m000063(2210, Orientation.Portrait);
			c0001e0.f00173f.m000063(2090, 0);
			c0001e0.f00173f.m000063(2280, 1800);
			c0001e0.f00173f.m000063(2290, 1800);
			c0001e0.f00173f.m000063(2300, 1440);
			c0001e0.f00173f.m000063(2310, 1440);
			c0001e0.f00173f.m000063(2320, 720);
			c0001e0.f00173f.m000063(2330, 720);
			c0001e0.f00173f.m000063(2312, 0);
			c0001e0.f00173f.m000063(2070, PaperTray.DefaultBin);
			c0001e0.f00173f.m000063(2080, PaperTray.DefaultBin);
			c0001e0.f00173f.m000063(2020, enum0001d6.f000a12);
			c0001e0.f00173f.m000063(2190, 0);
			c0001e0.f00173f.m000063(2010, NumberStyle.Arabic);
			c0001e0.f00173f.m000063(2050, false);
			c0001e0.f00173f.m000063(2200, 1);
			c0001e0.f00173f.m000063(2110, LineNumberRestartMode.RestartPage);
			c0001e0.f00173f.m000063(2120, 0);
			c0001e0.f00173f.m000063(2400, 0);
			c0001e0.f00173f.m000063(2180, 1);
			c0001e0.f00173f.m000063(2360, true);
			c0001e0.f00173f.m000063(2370, 720);
			c0001e0.f00173f.m000063(2350, 1);
			c0001e0.f00173f.m000063(2060, false);
			c0001e0.f00173f.m000063(2380, new c0001df());
			c0001e0.f00173f.m000063(2410, false);
			c0001e0.f00173f.m000063(2390, false);
			c0001e0.f00173f.m000063(2140, new Border());
			c0001e0.f00173f.m000063(2160, new Border());
			c0001e0.f00173f.m000063(2130, new Border());
			c0001e0.f00173f.m000063(2150, new Border());
			c0001e0.f00173f.m000063(2220, PageBorderAppliesTo.AllPages);
			c0001e0.f00173f.m000063(2240, PageBorderDistanceFrom.Text);
			c0001e0.f00173f.m000063(2230, true);
			c0001e0.f00173f.m000063(2420, 0);
			c0001e0.f00173f.m000063(2170, 0);
			c0001e0.f00173f.m000063(2430, 0);
			c0001e0.f00173f.m000063(2500, FootnoteLocation.BottomOfPage);
			c0001e0.f00173f.m000063(2530, NumberStyle.Arabic);
			c0001e0.f00173f.m000063(2520, 1);
			c0001e0.f00173f.m000063(2510, FootnoteNumberingRule.Continuous);
			c0001e0.f00173f.m000063(2600, FootnoteLocation.EndOfDocument);
			c0001e0.f00173f.m000063(2630, NumberStyle.LowercaseRoman);
			c0001e0.f00173f.m000063(2620, 1);
			c0001e0.f00173f.m000063(2610, FootnoteNumberingRule.Continuous);
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x000348B0 File Offset: 0x00032AB0
		internal void m0012e1()
		{
			if (!this.p00058c && this.p00034f.p000006 == 0)
			{
				this.p00058c = true;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x000348D0 File Offset: 0x00032AD0
		// (set) Token: 0x06000C73 RID: 3187 RVA: 0x000348E4 File Offset: 0x00032AE4
		internal NumberStyle p000582
		{
			get
			{
				return (NumberStyle)base.m0006a1(2010);
			}
			set
			{
				this.SetAttr(2010, value);
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x000348F8 File Offset: 0x00032AF8
		// (set) Token: 0x06000C75 RID: 3189 RVA: 0x0003490C File Offset: 0x00032B0C
		internal enum0001d6 p00030a
		{
			get
			{
				return (enum0001d6)base.m0006a1(2020);
			}
			set
			{
				this.SetAttr(2020, value);
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000C76 RID: 3190 RVA: 0x00034920 File Offset: 0x00032B20
		// (set) Token: 0x06000C77 RID: 3191 RVA: 0x00034934 File Offset: 0x00032B34
		internal SectionStart p000443
		{
			get
			{
				return (SectionStart)base.m0006a1(2030);
			}
			set
			{
				this.SetAttr(2030, value);
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000C78 RID: 3192 RVA: 0x00034948 File Offset: 0x00032B48
		// (set) Token: 0x06000C79 RID: 3193 RVA: 0x0003495C File Offset: 0x00032B5C
		internal bool p000583
		{
			get
			{
				return (bool)base.m0006a1(2040);
			}
			set
			{
				this.SetAttr(2040, value);
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000C7A RID: 3194 RVA: 0x00034970 File Offset: 0x00032B70
		// (set) Token: 0x06000C7B RID: 3195 RVA: 0x00034984 File Offset: 0x00032B84
		internal bool p000584
		{
			get
			{
				return (bool)base.m0006a1(2050);
			}
			set
			{
				this.SetAttr(2050, value);
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000C7C RID: 3196 RVA: 0x00034998 File Offset: 0x00032B98
		// (set) Token: 0x06000C7D RID: 3197 RVA: 0x000349AC File Offset: 0x00032BAC
		internal bool p000585
		{
			get
			{
				return (bool)base.m0006a1(2060);
			}
			set
			{
				this.SetAttr(2060, value);
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000C7E RID: 3198 RVA: 0x000349C0 File Offset: 0x00032BC0
		// (set) Token: 0x06000C7F RID: 3199 RVA: 0x000349D4 File Offset: 0x00032BD4
		internal PaperTray p000457
		{
			get
			{
				return (PaperTray)base.m0006a1(2070);
			}
			set
			{
				this.SetAttr(2070, value);
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000C80 RID: 3200 RVA: 0x000349E8 File Offset: 0x00032BE8
		// (set) Token: 0x06000C81 RID: 3201 RVA: 0x000349FC File Offset: 0x00032BFC
		internal PaperTray p000458
		{
			get
			{
				return (PaperTray)base.m0006a1(2080);
			}
			set
			{
				this.SetAttr(2080, value);
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x00034A10 File Offset: 0x00032C10
		// (set) Token: 0x06000C83 RID: 3203 RVA: 0x00034A24 File Offset: 0x00032C24
		internal bool p000586
		{
			get
			{
				return (bool)base.m0006a1(2100);
			}
			set
			{
				this.SetAttr(2100, value);
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x00034A38 File Offset: 0x00032C38
		// (set) Token: 0x06000C85 RID: 3205 RVA: 0x00034A4C File Offset: 0x00032C4C
		internal LineNumberRestartMode p000587
		{
			get
			{
				return (LineNumberRestartMode)base.m0006a1(2110);
			}
			set
			{
				this.SetAttr(2110, value);
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x00034A60 File Offset: 0x00032C60
		// (set) Token: 0x06000C87 RID: 3207 RVA: 0x00034A74 File Offset: 0x00032C74
		internal int p000588
		{
			get
			{
				return (int)base.m0006a1(2120);
			}
			set
			{
				this.SetAttr(2120, value);
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x00034A88 File Offset: 0x00032C88
		// (set) Token: 0x06000C89 RID: 3209 RVA: 0x00034A9C File Offset: 0x00032C9C
		internal Border p0000c4
		{
			get
			{
				return (Border)base.m0006a1(2130);
			}
			set
			{
				this.SetAttr(2130, value);
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000C8A RID: 3210 RVA: 0x00034AAC File Offset: 0x00032CAC
		// (set) Token: 0x06000C8B RID: 3211 RVA: 0x00034AC0 File Offset: 0x00032CC0
		internal Border p0000c6
		{
			get
			{
				return (Border)base.m0006a1(2140);
			}
			set
			{
				this.SetAttr(2140, value);
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x00034AD0 File Offset: 0x00032CD0
		// (set) Token: 0x06000C8D RID: 3213 RVA: 0x00034AE4 File Offset: 0x00032CE4
		internal Border p0000c5
		{
			get
			{
				return (Border)base.m0006a1(2150);
			}
			set
			{
				this.SetAttr(2150, value);
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x00034AF4 File Offset: 0x00032CF4
		// (set) Token: 0x06000C8F RID: 3215 RVA: 0x00034B08 File Offset: 0x00032D08
		internal Border p0000c7
		{
			get
			{
				return (Border)base.m0006a1(2160);
			}
			set
			{
				this.SetAttr(2160, value);
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x00034B18 File Offset: 0x00032D18
		// (set) Token: 0x06000C91 RID: 3217 RVA: 0x00034B2C File Offset: 0x00032D2C
		internal int p00030c
		{
			get
			{
				return (int)base.m0006a1(2170);
			}
			set
			{
				this.SetAttr(2170, value);
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x00034B40 File Offset: 0x00032D40
		// (set) Token: 0x06000C93 RID: 3219 RVA: 0x00034B54 File Offset: 0x00032D54
		internal int p000589
		{
			get
			{
				return (int)base.m0006a1(2180);
			}
			set
			{
				this.SetAttr(2180, value);
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x00034B68 File Offset: 0x00032D68
		// (set) Token: 0x06000C95 RID: 3221 RVA: 0x00034B7C File Offset: 0x00032D7C
		internal int p000309
		{
			get
			{
				return (int)base.m0006a1(2190);
			}
			set
			{
				this.SetAttr(2190, value);
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x00034B90 File Offset: 0x00032D90
		// (set) Token: 0x06000C97 RID: 3223 RVA: 0x00034BA4 File Offset: 0x00032DA4
		internal int p000456
		{
			get
			{
				return (int)base.m0006a1(2200);
			}
			set
			{
				this.SetAttr(2200, value);
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x00034BB8 File Offset: 0x00032DB8
		// (set) Token: 0x06000C99 RID: 3225 RVA: 0x00034BCC File Offset: 0x00032DCC
		internal Orientation p00058a
		{
			get
			{
				return (Orientation)base.m0006a1(2210);
			}
			set
			{
				this.SetAttr(2210, value);
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000C9A RID: 3226 RVA: 0x00034BE0 File Offset: 0x00032DE0
		// (set) Token: 0x06000C9B RID: 3227 RVA: 0x00034BF4 File Offset: 0x00032DF4
		internal PageBorderAppliesTo p000451
		{
			get
			{
				return (PageBorderAppliesTo)base.m0006a1(2220);
			}
			set
			{
				this.SetAttr(2220, value);
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000C9C RID: 3228 RVA: 0x00034C08 File Offset: 0x00032E08
		// (set) Token: 0x06000C9D RID: 3229 RVA: 0x00034C1C File Offset: 0x00032E1C
		internal bool p00058b
		{
			get
			{
				return (bool)base.m0006a1(2230);
			}
			set
			{
				this.SetAttr(2230, value);
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x00034C30 File Offset: 0x00032E30
		// (set) Token: 0x06000C9F RID: 3231 RVA: 0x00034C44 File Offset: 0x00032E44
		internal PageBorderDistanceFrom p000450
		{
			get
			{
				return (PageBorderDistanceFrom)base.m0006a1(2240);
			}
			set
			{
				this.SetAttr(2240, value);
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000CA0 RID: 3232 RVA: 0x00034C58 File Offset: 0x00032E58
		// (set) Token: 0x06000CA1 RID: 3233 RVA: 0x00034C6C File Offset: 0x00032E6C
		internal int p000444
		{
			get
			{
				return (int)base.m0006a1(2260);
			}
			set
			{
				this.SetAttr(2260, value);
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000CA2 RID: 3234 RVA: 0x00034C80 File Offset: 0x00032E80
		// (set) Token: 0x06000CA3 RID: 3235 RVA: 0x00034C94 File Offset: 0x00032E94
		internal int p000445
		{
			get
			{
				return (int)base.m0006a1(2270);
			}
			set
			{
				this.SetAttr(2270, value);
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000CA4 RID: 3236 RVA: 0x00034CA8 File Offset: 0x00032EA8
		// (set) Token: 0x06000CA5 RID: 3237 RVA: 0x00034CBC File Offset: 0x00032EBC
		internal int p000446
		{
			get
			{
				return (int)base.m0006a1(2280);
			}
			set
			{
				this.SetAttr(2280, value);
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x00034CD0 File Offset: 0x00032ED0
		// (set) Token: 0x06000CA7 RID: 3239 RVA: 0x00034CE4 File Offset: 0x00032EE4
		internal int p000447
		{
			get
			{
				return (int)base.m0006a1(2290);
			}
			set
			{
				this.SetAttr(2290, value);
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x00034CF8 File Offset: 0x00032EF8
		// (set) Token: 0x06000CA9 RID: 3241 RVA: 0x00034D0C File Offset: 0x00032F0C
		internal int p000448
		{
			get
			{
				return (int)base.m0006a1(2300);
			}
			set
			{
				this.SetAttr(2300, value);
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000CAA RID: 3242 RVA: 0x00034D20 File Offset: 0x00032F20
		// (set) Token: 0x06000CAB RID: 3243 RVA: 0x00034D34 File Offset: 0x00032F34
		internal int p000449
		{
			get
			{
				return (int)base.m0006a1(2310);
			}
			set
			{
				this.SetAttr(2310, value);
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x00034D48 File Offset: 0x00032F48
		// (set) Token: 0x06000CAD RID: 3245 RVA: 0x00034D5C File Offset: 0x00032F5C
		internal int p000454
		{
			get
			{
				return (int)base.m0006a1(2312);
			}
			set
			{
				this.SetAttr(2312, value);
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000CAE RID: 3246 RVA: 0x00034D70 File Offset: 0x00032F70
		// (set) Token: 0x06000CAF RID: 3247 RVA: 0x00034D84 File Offset: 0x00032F84
		internal int p00044a
		{
			get
			{
				return (int)base.m0006a1(2320);
			}
			set
			{
				this.SetAttr(2320, value);
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x00034D98 File Offset: 0x00032F98
		// (set) Token: 0x06000CB1 RID: 3249 RVA: 0x00034DAC File Offset: 0x00032FAC
		internal int p00044b
		{
			get
			{
				return (int)base.m0006a1(2330);
			}
			set
			{
				this.SetAttr(2330, value);
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x00034DC0 File Offset: 0x00032FC0
		// (set) Token: 0x06000CB3 RID: 3251 RVA: 0x00034DD4 File Offset: 0x00032FD4
		internal PageVerticalAlignment p0002ef
		{
			get
			{
				return (PageVerticalAlignment)base.m0006a1(2340);
			}
			set
			{
				this.SetAttr(2340, value);
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x00034DE8 File Offset: 0x00032FE8
		// (set) Token: 0x06000CB5 RID: 3253 RVA: 0x00034DFC File Offset: 0x00032FFC
		internal int p00034e
		{
			get
			{
				return (int)base.m0006a1(2350);
			}
			set
			{
				this.SetAttr(2350, value);
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x00034E10 File Offset: 0x00033010
		// (set) Token: 0x06000CB7 RID: 3255 RVA: 0x00034E24 File Offset: 0x00033024
		internal bool p00058c
		{
			get
			{
				return (bool)base.m0006a1(2360);
			}
			set
			{
				this.SetAttr(2360, value);
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x00034E38 File Offset: 0x00033038
		// (set) Token: 0x06000CB9 RID: 3257 RVA: 0x00034E4C File Offset: 0x0003304C
		internal int p00058d
		{
			get
			{
				return (int)base.m0006a1(2370);
			}
			set
			{
				this.SetAttr(2370, value);
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x00034E60 File Offset: 0x00033060
		// (set) Token: 0x06000CBB RID: 3259 RVA: 0x00034E74 File Offset: 0x00033074
		internal c0001df p00034f
		{
			get
			{
				return (c0001df)base.m0006a1(2380);
			}
			set
			{
				this.SetAttr(2380, value);
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x00034E84 File Offset: 0x00033084
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x00034E98 File Offset: 0x00033098
		internal bool p000310
		{
			get
			{
				return (bool)base.m0006a1(2390);
			}
			set
			{
				this.SetAttr(2390, value);
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x00034EAC File Offset: 0x000330AC
		// (set) Token: 0x06000CBF RID: 3263 RVA: 0x00034EC0 File Offset: 0x000330C0
		internal int p00058e
		{
			get
			{
				return (int)base.m0006a1(2400);
			}
			set
			{
				this.SetAttr(2400, value);
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x00034ED4 File Offset: 0x000330D4
		// (set) Token: 0x06000CC1 RID: 3265 RVA: 0x00034EE8 File Offset: 0x000330E8
		internal bool p00058f
		{
			get
			{
				return (bool)base.m0006a1(2410);
			}
			set
			{
				this.SetAttr(2410, value);
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x00034EFC File Offset: 0x000330FC
		// (set) Token: 0x06000CC3 RID: 3267 RVA: 0x00034F10 File Offset: 0x00033110
		internal int p00030b
		{
			get
			{
				return (int)base.m0006a1(2420);
			}
			set
			{
				this.SetAttr(2420, value);
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x00034F24 File Offset: 0x00033124
		// (set) Token: 0x06000CC5 RID: 3269 RVA: 0x00034F38 File Offset: 0x00033138
		internal enum0001dd p00030e
		{
			get
			{
				return (enum0001dd)base.m0006a1(2430);
			}
			set
			{
				this.SetAttr(2430, value);
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x00034F4C File Offset: 0x0003314C
		// (set) Token: 0x06000CC7 RID: 3271 RVA: 0x00034F60 File Offset: 0x00033160
		internal enum0001ca p00030d
		{
			get
			{
				return (enum0001ca)base.m0006a1(2440);
			}
			set
			{
				this.SetAttr(2440, value);
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x00034F74 File Offset: 0x00033174
		// (set) Token: 0x06000CC9 RID: 3273 RVA: 0x00034F88 File Offset: 0x00033188
		internal bool p000590
		{
			get
			{
				return (bool)base.m0006a1(2450);
			}
			set
			{
				this.SetAttr(2450, value);
			}
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00034F9C File Offset: 0x0003319C
		public object m000537(int p0)
		{
			return base.m0006ed(p0);
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00034FA8 File Offset: 0x000331A8
		public object m000538(int p0)
		{
			return base.m0006ee(p0);
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x00034FB4 File Offset: 0x000331B4
		public void m000539(int p0, object p1)
		{
			this.SetAttr(p0, p1);
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x00034FC0 File Offset: 0x000331C0
		public void m00053a()
		{
			this.ClearAttrs();
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x00034FC8 File Offset: 0x000331C8
		protected override c000212 GetDefaults()
		{
			return c0001e0.f00173f;
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x00034FD0 File Offset: 0x000331D0
		internal static object m0012dd(int p0)
		{
			return c0001e0.f00173f.m0006a1(p0);
		}

		// Token: 0x04000ADC RID: 2780
		private static readonly c0001e0 f00173f = new c0001e0();
	}
}
