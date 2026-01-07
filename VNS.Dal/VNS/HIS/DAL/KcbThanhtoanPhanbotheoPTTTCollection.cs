using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000E2 RID: 226
	[Serializable]
	public class KcbThanhtoanPhanbotheoPTTTCollection : ActiveList<KcbThanhtoanPhanbotheoPTTT, KcbThanhtoanPhanbotheoPTTTCollection>
	{
		// Token: 0x06001E17 RID: 7703 RVA: 0x00073594 File Offset: 0x00071794
		public KcbThanhtoanPhanbotheoPTTTCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbThanhtoanPhanbotheoPTTT kcbThanhtoanPhanbotheoPTTT = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbThanhtoanPhanbotheoPTTT.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbThanhtoanPhanbotheoPTTT, null);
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
						base.Remove(kcbThanhtoanPhanbotheoPTTT);
						break;
					}
				}
			}
			return this;
		}
	}
}
