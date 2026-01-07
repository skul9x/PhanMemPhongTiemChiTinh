using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000183 RID: 387
	[Serializable]
	public class SysScreenCollection : ActiveList<SysScreen, SysScreenCollection>
	{
		// Token: 0x06002F03 RID: 12035 RVA: 0x000BC654 File Offset: 0x000BA854
		public SysScreenCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysScreen sysScreen = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysScreen.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysScreen, null);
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
						base.Remove(sysScreen);
						break;
					}
				}
			}
			return this;
		}
	}
}
