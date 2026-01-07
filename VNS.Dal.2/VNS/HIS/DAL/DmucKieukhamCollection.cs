using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200005A RID: 90
	[Serializable]
	public class DmucKieukhamCollection : ActiveList<DmucKieukham, DmucKieukhamCollection>
	{
		// Token: 0x06000904 RID: 2308 RVA: 0x0001EEAC File Offset: 0x0001D0AC
		public DmucKieukhamCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucKieukham dmucKieukham = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucKieukham.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucKieukham, null);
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
						base.Remove(dmucKieukham);
						break;
					}
				}
			}
			return this;
		}
	}
}
