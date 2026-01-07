using System;
using System.CodeDom.Compiler;
using System.ServiceModel;

namespace VMS.API.Binding.CheckCard
{
	// Token: 0x0200000C RID: 12
	[GeneratedCode("System.ServiceModel", "4.0.0.0")]
	[ServiceContract(ConfigurationName = "CheckCard.ILichSuKCB")]
	public interface ILichSuKCB
	{
		// Token: 0x060000C0 RID: 192
		[OperationContract(Action = "http://tempuri.org/ILichSuKCB/KiemTraTheBh_366", ReplyAction = "http://tempuri.org/ILichSuKCB/KiemTraTheBh_366Response")]
		KQNhanLichSuKCBBS KiemTraTheBh_366(ApiTheBHYT apiTheBhyt);

		// Token: 0x060000C1 RID: 193
		[OperationContract(Action = "http://tempuri.org/ILichSuKCB/KiemTraTheBh_595", ReplyAction = "http://tempuri.org/ILichSuKCB/KiemTraTheBh_595Response")]
		KQNhanLichSuKCB KiemTraTheBh_595(ApiTheBHYT apiTheBhyt);
	}
}
