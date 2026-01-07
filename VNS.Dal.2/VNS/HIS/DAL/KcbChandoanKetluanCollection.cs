using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000B6 RID: 182
	[Serializable]
	public class KcbChandoanKetluanCollection : ActiveList<KcbChandoanKetluan, KcbChandoanKetluanCollection>
	{
		// Token: 0x0600166C RID: 5740 RVA: 0x00053148 File Offset: 0x00051348
		public KcbChandoanKetluanCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbChandoanKetluan kcbChandoanKetluan = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbChandoanKetluan.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbChandoanKetluan, null);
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
						base.Remove(kcbChandoanKetluan);
						break;
					}
				}
			}
			return this;
		}
	}
}
