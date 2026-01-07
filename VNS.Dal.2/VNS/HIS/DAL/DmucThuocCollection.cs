using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200007E RID: 126
	[Serializable]
	public class DmucThuocCollection : ActiveList<DmucThuoc, DmucThuocCollection>
	{
		// Token: 0x06000C1A RID: 3098 RVA: 0x00027B80 File Offset: 0x00025D80
		public DmucThuocCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucThuoc dmucThuoc = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucThuoc.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucThuoc, null);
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
						base.Remove(dmucThuoc);
						break;
					}
				}
			}
			return this;
		}
	}
}
