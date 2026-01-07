using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000016 RID: 22
	[Serializable]
	public class DmucBhytChitraDacbietCollection : ActiveList<DmucBhytChitraDacbiet, DmucBhytChitraDacbietCollection>
	{
		// Token: 0x060001DF RID: 479 RVA: 0x00007388 File Offset: 0x00005588
		public DmucBhytChitraDacbietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucBhytChitraDacbiet dmucBhytChitraDacbiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucBhytChitraDacbiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucBhytChitraDacbiet, null);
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
						base.Remove(dmucBhytChitraDacbiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
