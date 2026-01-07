using System;

namespace RestSharp.Deserializers
{
	// Token: 0x0200001C RID: 28
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, Inherited = false)]
	public sealed class DeserializeAsAttribute : Attribute
	{
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00004809 File Offset: 0x00002A09
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00004811 File Offset: 0x00002A11
		public string Name { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600010E RID: 270 RVA: 0x0000481A File Offset: 0x00002A1A
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00004822 File Offset: 0x00002A22
		public bool Attribute { get; set; }
	}
}
