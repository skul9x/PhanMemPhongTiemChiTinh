using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000172 RID: 370
	[Serializable]
	public class NoitruChiphithemCollection : ActiveList<NoitruChiphithem, NoitruChiphithemCollection>
	{
		// Token: 0x0600325A RID: 12890 RVA: 0x000C0578 File Offset: 0x000BE778
		public NoitruChiphithemCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				NoitruChiphithem noitruChiphithem = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = noitruChiphithem.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(noitruChiphithem, null);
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
						base.Remove(noitruChiphithem);
						break;
					}
				}
			}
			return this;
		}
	}
}
