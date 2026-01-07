using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public class DmucBenhCollection : ActiveList<DmucBenh, DmucBenhCollection>
	{
		// Token: 0x060000E0 RID: 224 RVA: 0x00004770 File Offset: 0x00002970
		public DmucBenhCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucBenh dmucBenh = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucBenh.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucBenh, null);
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
						base.Remove(dmucBenh);
						break;
					}
				}
			}
			return this;
		}
	}
}
