using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200003A RID: 58
	[Serializable]
	public class DmucGoikhamCollection : ActiveList<DmucGoikham, DmucGoikhamCollection>
	{
		// Token: 0x06000589 RID: 1417 RVA: 0x00013B2C File Offset: 0x00011D2C
		public DmucGoikhamCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucGoikham dmucGoikham = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucGoikham.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucGoikham, null);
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
						base.Remove(dmucGoikham);
						break;
					}
				}
			}
			return this;
		}
	}
}
