using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace VMS.API.Binding.CheckCard
{
	// Token: 0x0200000E RID: 14
	[GeneratedCode("System.ServiceModel", "4.0.0.0")]
	[DebuggerStepThrough]
	public class LichSuKCBClient : ClientBase<ILichSuKCB>, ILichSuKCB
	{
		// Token: 0x060000C2 RID: 194 RVA: 0x00003D6D File Offset: 0x00001F6D
		public LichSuKCBClient()
		{
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00003D78 File Offset: 0x00001F78
		public LichSuKCBClient(string endpointConfigurationName) : base(endpointConfigurationName)
		{
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00003D84 File Offset: 0x00001F84
		public LichSuKCBClient(string endpointConfigurationName, string remoteAddress) : base(endpointConfigurationName, remoteAddress)
		{
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00003D91 File Offset: 0x00001F91
		public LichSuKCBClient(string endpointConfigurationName, EndpointAddress remoteAddress) : base(endpointConfigurationName, remoteAddress)
		{
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00003D9E File Offset: 0x00001F9E
		public LichSuKCBClient(Binding binding, EndpointAddress remoteAddress) : base(binding, remoteAddress)
		{
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00003DAC File Offset: 0x00001FAC
		public KQNhanLichSuKCBBS KiemTraTheBh_366(ApiTheBHYT apiTheBhyt)
		{
			return base.Channel.KiemTraTheBh_366(apiTheBhyt);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00003DCC File Offset: 0x00001FCC
		public KQNhanLichSuKCB KiemTraTheBh_595(ApiTheBHYT apiTheBhyt)
		{
			return base.Channel.KiemTraTheBh_595(apiTheBhyt);
		}
	}
}
