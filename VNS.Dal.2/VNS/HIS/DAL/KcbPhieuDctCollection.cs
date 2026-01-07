using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000FA RID: 250
	[Serializable]
	public class KcbPhieuDctCollection : ActiveList<KcbPhieuDct, KcbPhieuDctCollection>
	{
		// Token: 0x0600225E RID: 8798 RVA: 0x00084714 File Offset: 0x00082914
		public KcbPhieuDctCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbPhieuDct kcbPhieuDct = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbPhieuDct.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbPhieuDct, null);
						Comparison comparison = where.Comparison;
						if (comparison == Comparison.Equals)
						{
							if (!value.Equals(where.ParameterValue))
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						base.Remove(kcbPhieuDct);
						break;
					}
				}
			}
			return this;
		}
	}
}
