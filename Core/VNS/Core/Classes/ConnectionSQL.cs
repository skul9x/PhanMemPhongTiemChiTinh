using System;
using VNS.Libs;
using VNS.Properties;

namespace VNS.Core.Classes
{
	// Token: 0x02000002 RID: 2
	public class ConnectionSQL
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public bool ReadConfig()
		{
			bool result;
			try
			{
				PropertyLib._ConfigProperties = PropertyLib.GetConfigProperties();
				globalVariables.ServerName = PropertyLib._ConfigProperties.DataBaseServer;
				globalVariables.sUName = PropertyLib._ConfigProperties.UID;
				globalVariables.sPwd = PropertyLib._ConfigProperties.PWD;
				globalVariables.sDbName = PropertyLib._ConfigProperties.DataBaseName;
				globalVariables.sMenuStyle = "DOCKING";
				globalVariables.MA_KHOA_THIEN = PropertyLib._ConfigProperties.MaKhoa;
				globalVariables.MA_PHONG_THIEN = PropertyLib._ConfigProperties.Maphong;
				globalVariables.SOMAYLE = PropertyLib._ConfigProperties.Somayle;
				globalVariables.MIN_STT = PropertyLib._ConfigProperties.Min;
				globalVariables.MAX_STT = PropertyLib._ConfigProperties.Max;
				result = true;
			}
			catch (Exception ex)
			{
				Utility.ShowMsg("Lỗi khi load file Config.xml\n" + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002138 File Offset: 0x00000338
		public string KhoiTaoKetNoi()
		{
			return string.Format("workstation id={0};packet size=4096;data source={0};persist security info=False;initial catalog={1};uid={2};pwd={3}", new object[]
			{
				globalVariables.ServerName,
				globalVariables.sDbName,
				globalVariables.sUName,
				globalVariables.sPwd
			});
		}
	}
}
