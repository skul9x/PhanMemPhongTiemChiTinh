using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000D6 RID: 214
	[Serializable]
	public class KcbQmCollection : ActiveList<KcbQm, KcbQmCollection>
	{
		// Token: 0x06001C16 RID: 7190 RVA: 0x0006B2E0 File Offset: 0x000694E0
		public KcbQmCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbQm kcbQm = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbQm.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbQm, null);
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
						base.Remove(kcbQm);
						break;
					}
				}
			}
			return this;
		}
	}
}
