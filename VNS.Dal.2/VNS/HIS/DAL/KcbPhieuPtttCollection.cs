using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000106 RID: 262
	[Serializable]
	public class KcbPhieuPtttCollection : ActiveList<KcbPhieuPttt, KcbPhieuPtttCollection>
	{
		// Token: 0x06002384 RID: 9092 RVA: 0x00088038 File Offset: 0x00086238
		public KcbPhieuPtttCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbPhieuPttt kcbPhieuPttt = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbPhieuPttt.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbPhieuPttt, null);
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
						base.Remove(kcbPhieuPttt);
						break;
					}
				}
			}
			return this;
		}
	}
}
