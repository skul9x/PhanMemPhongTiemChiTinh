using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200003F RID: 63
	internal class ParameterFieldsInfos : ParameterFields
	{
		// Token: 0x06000369 RID: 873 RVA: 0x000183F9 File Offset: 0x000173F9
		internal ParameterFieldsInfos()
		{
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00018404 File Offset: 0x00017404
		public ParameterFieldsInfos(ParameterFields paramFlds)
		{
			for (int i = 0; i < paramFlds.Count; i++)
			{
				this.Add(new ParameterFieldInfo(paramFlds[i]));
			}
		}

		// Token: 0x170000A6 RID: 166
		public ParameterFieldInfo this[int index]
		{
			get
			{
				object obj = base[index];
				return (ParameterFieldInfo)obj;
			}
		}
	}
}
