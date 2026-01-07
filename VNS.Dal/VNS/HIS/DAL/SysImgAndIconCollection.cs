using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000167 RID: 359
	[Serializable]
	public class SysImgAndIconCollection : ActiveList<SysImgAndIcon, SysImgAndIconCollection>
	{
		// Token: 0x06002C5E RID: 11358 RVA: 0x000B43A4 File Offset: 0x000B25A4
		public SysImgAndIconCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysImgAndIcon sysImgAndIcon = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysImgAndIcon.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysImgAndIcon, null);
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
						base.Remove(sysImgAndIcon);
						break;
					}
				}
			}
			return this;
		}
	}
}
