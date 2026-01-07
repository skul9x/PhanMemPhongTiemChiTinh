using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001F3 RID: 499
	[Serializable]
	public class SysImgAndIconCollection : ActiveList<SysImgAndIcon, SysImgAndIconCollection>
	{
		// Token: 0x060040CD RID: 16589 RVA: 0x0010CEAC File Offset: 0x0010B0AC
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
