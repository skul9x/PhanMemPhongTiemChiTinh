using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000257 RID: 599
	[Serializable]
	public class TLogCollection : ActiveList<TLog, TLogCollection>
	{
		// Token: 0x060049F2 RID: 18930 RVA: 0x00128780 File Offset: 0x00126980
		public TLogCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TLog tlog = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tlog.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tlog, null);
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
						base.Remove(tlog);
						break;
					}
				}
			}
			return this;
		}
	}
}
