using System;
using System.Runtime.Serialization;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200006D RID: 109
	internal class JNSH : SerializationBinder
	{
		// Token: 0x06000A7E RID: 2686 RVA: 0x00051350 File Offset: 0x0004F550
		public override Type BindToType(string assemblyName, string typeName)
		{
			Type result;
			try
			{
				if (assemblyName == a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒼᓌᓑᓎᓍᓞᓕᓎ"))
				{
					result = Type.GetType(typeName);
				}
				else if (assemblyName.StartsWith(a.a("ᒳᓊᓗᓞᓜᒗᓀᓒᓗᓍᓘᓠᓜᒗᒼᓌᓑᓎᓍᓞᓕᓎ")))
				{
					result = Type.GetType(typeName);
				}
				else
				{
					result = null;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}
	}
}
