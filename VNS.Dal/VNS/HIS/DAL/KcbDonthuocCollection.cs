using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000A6 RID: 166
	[Serializable]
	public class KcbDonthuocCollection : ActiveList<KcbDonthuoc, KcbDonthuocCollection>
	{
		// Token: 0x06001481 RID: 5249 RVA: 0x0004CD48 File Offset: 0x0004AF48
		public KcbDonthuocCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbDonthuoc kcbDonthuoc = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbDonthuoc.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbDonthuoc, null);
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
						base.Remove(kcbDonthuoc);
						break;
					}
				}
			}
			return this;
		}
	}
}
