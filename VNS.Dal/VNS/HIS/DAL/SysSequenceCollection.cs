using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000187 RID: 391
	[Serializable]
	public class SysSequenceCollection : ActiveList<SysSequence, SysSequenceCollection>
	{
		// Token: 0x06002F4E RID: 12110 RVA: 0x000BD1A8 File Offset: 0x000BB3A8
		public SysSequenceCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysSequence sysSequence = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysSequence.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysSequence, null);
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
						base.Remove(sysSequence);
						break;
					}
				}
			}
			return this;
		}
	}
}
