using System;
using System.Collections;
using System.Drawing;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001A6 RID: 422
	public class FontColor
	{
		// Token: 0x170001FB RID: 507
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x0001E8E8 File Offset: 0x0001D8E8
		// (set) Token: 0x0600085E RID: 2142 RVA: 0x0001E900 File Offset: 0x0001D900
		public string FaceName
		{
			get
			{
				return this.m_FaceName;
			}
			set
			{
				this.m_FaceName = value;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x0001E90C File Offset: 0x0001D90C
		// (set) Token: 0x06000860 RID: 2144 RVA: 0x0001E924 File Offset: 0x0001D924
		public string FaceScript
		{
			get
			{
				return this.m_FaceScript;
			}
			set
			{
				this.m_FaceScript = value;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x0001E930 File Offset: 0x0001D930
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x0001E948 File Offset: 0x0001D948
		public byte PitchAndFamily
		{
			get
			{
				return this.m_PitchAndFamily;
			}
			set
			{
				this.m_PitchAndFamily = value;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x0001E954 File Offset: 0x0001D954
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x0001E96C File Offset: 0x0001D96C
		public byte CharSet
		{
			get
			{
				return this.m_CharSet;
			}
			set
			{
				this.m_CharSet = value;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x0001E978 File Offset: 0x0001D978
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x0001E990 File Offset: 0x0001D990
		public int Weight
		{
			get
			{
				return this.m_Weight;
			}
			set
			{
				this.m_Weight = value;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x0001E99C File Offset: 0x0001D99C
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x0001E9B4 File Offset: 0x0001D9B4
		public int FontSize
		{
			get
			{
				return this.m_FontSize;
			}
			set
			{
				this.m_FontSize = value;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x0001E9C0 File Offset: 0x0001D9C0
		// (set) Token: 0x0600086A RID: 2154 RVA: 0x0001E9D8 File Offset: 0x0001D9D8
		public int ServerPrinterMetricsHeight
		{
			get
			{
				return this.m_ServerPrinterMetricsHeight;
			}
			set
			{
				this.m_ServerPrinterMetricsHeight = value;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x0001E9E4 File Offset: 0x0001D9E4
		// (set) Token: 0x0600086C RID: 2156 RVA: 0x0001E9FC File Offset: 0x0001D9FC
		public int FontType
		{
			get
			{
				return this.m_FontType;
			}
			set
			{
				this.m_FontType = value;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0001EA08 File Offset: 0x0001DA08
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x0001EA20 File Offset: 0x0001DA20
		public bool Italic
		{
			get
			{
				return this.m_Italic;
			}
			set
			{
				this.m_Italic = value;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x0001EA2C File Offset: 0x0001DA2C
		// (set) Token: 0x06000870 RID: 2160 RVA: 0x0001EA44 File Offset: 0x0001DA44
		public bool Underlined
		{
			get
			{
				return this.m_Underlined;
			}
			set
			{
				this.m_Underlined = value;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x0001EA50 File Offset: 0x0001DA50
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x0001EA68 File Offset: 0x0001DA68
		public bool StrikeOut
		{
			get
			{
				return this.m_StrikeOut;
			}
			set
			{
				this.m_StrikeOut = value;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x0001EA74 File Offset: 0x0001DA74
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x0001EA8C File Offset: 0x0001DA8C
		public bool RotatedFont
		{
			get
			{
				return this.m_RotatedFont;
			}
			set
			{
				this.m_RotatedFont = value;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x0001EA98 File Offset: 0x0001DA98
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x0001EAB0 File Offset: 0x0001DAB0
		public Color ForeColor
		{
			get
			{
				return this.m_Color;
			}
			set
			{
				this.m_Color = value;
			}
		}

		// Token: 0x17000208 RID: 520
		// (set) Token: 0x06000877 RID: 2167 RVA: 0x0001EABC File Offset: 0x0001DABC
		internal uint DefaultVector
		{
			set
			{
				PropertyMapItem propertyMapItem;
				propertyMapItem.Key = 1;
				propertyMapItem.KeyValue = ((value & 1U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 2;
				propertyMapItem.KeyValue = ((value & 2U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
			}
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x0001EB20 File Offset: 0x0001DB20
		public bool IsOverridden(FontColorProperty property)
		{
			for (int i = 0; i < this.m_PropertyMap.Count; i++)
			{
				PropertyMapItem propertyMapItem = (PropertyMapItem)this.m_PropertyMap[i];
				if (propertyMapItem.Key == (int)property)
				{
					return propertyMapItem.KeyValue;
				}
			}
			return false;
		}

		// Token: 0x0400102F RID: 4143
		private string m_FaceName;

		// Token: 0x04001030 RID: 4144
		private string m_FaceScript;

		// Token: 0x04001031 RID: 4145
		private byte m_CharSet = 0;

		// Token: 0x04001032 RID: 4146
		private byte m_PitchAndFamily = 0;

		// Token: 0x04001033 RID: 4147
		private int m_FontType = 0;

		// Token: 0x04001034 RID: 4148
		private int m_FontSize = 0;

		// Token: 0x04001035 RID: 4149
		private int m_ServerPrinterMetricsHeight = 0;

		// Token: 0x04001036 RID: 4150
		private int m_Weight = 0;

		// Token: 0x04001037 RID: 4151
		private bool m_Italic = false;

		// Token: 0x04001038 RID: 4152
		private bool m_Underlined = false;

		// Token: 0x04001039 RID: 4153
		private bool m_StrikeOut = false;

		// Token: 0x0400103A RID: 4154
		private Color m_Color;

		// Token: 0x0400103B RID: 4155
		private ArrayList m_PropertyMap = new ArrayList();

		// Token: 0x0400103C RID: 4156
		private bool m_RotatedFont = false;
	}
}
