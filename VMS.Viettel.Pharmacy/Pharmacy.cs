using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Text;
using Newtonsoft.Json;
using NLog;
using NLog.Config;
using NLog.Targets;
using VMS.Viettel.Pharmacy.Model;

namespace VMS.Viettel.Pharmacy
{
	// Token: 0x02000012 RID: 18
	public class Pharmacy : IPharmacy
	{
		// Token: 0x060000B3 RID: 179 RVA: 0x00002BEC File Offset: 0x00000DEC
		private Pharmacy()
		{
			Pharmacy.LogConfig();
			this._log = LogManager.GetCurrentClassLogger();
			this.url = ConfigurationManager.AppSettings["URL"];
			this.username = ConfigurationManager.AppSettings["UserName"];
			this.password = ConfigurationManager.AppSettings["Password"];
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00002C74 File Offset: 0x00000E74
		public static void LogConfig()
		{
			try
			{
				LoggingConfiguration loggingConfiguration = new LoggingConfiguration();
				FileTarget target = new FileTarget
				{
					FileName = "${basedir}/bin/MyLog/${date:format=yyyy}/${date:format=MM}/${date:format=dd}/${logger}.log",
					Layout = "${date:format=dd/MM/yyyy HH\\:mm\\:ss\\.fff}|${threadid}|${level}|${logger}|${message}",
					ArchiveAboveSize = 5242880L,
					Encoding = Encoding.UTF8
				};
				loggingConfiguration.AddTarget("file", target);
				loggingConfiguration.LoggingRules.Add(new LoggingRule("*", LogLevel.Trace, target));
				LogManager.Configuration = loggingConfiguration;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00002D14 File Offset: 0x00000F14
		private bool GetTokenKey(ref string maketqua, ref string token)
		{
			bool result2;
			try
			{
				KQTokenKey kqtokenKey = new KQTokenKey();
				using (HttpClient httpClient = new HttpClient())
				{
					this._log.Trace(this.url);
					httpClient.BaseAddress = new Uri(this.url);
					httpClient.DefaultRequestHeaders.Accept.Clear();
					httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
					DangNhap dangNhap = new DangNhap();
					dangNhap.username = this.username;
					dangNhap.password = this.password;
					Dictionary<string, string> nameValueCollection = new Dictionary<string, string>
					{
						{
							"username",
							this.username
						},
						{
							"password",
							this.password
						}
					};
					FormUrlEncodedContent content = new FormUrlEncodedContent(nameValueCollection);
					HttpResponseMessage result = httpClient.PostAsync("https://gpp.com.vn/api/tai_khoan/dang_nhap", content).Result;
					if (result.IsSuccessStatusCode)
					{
						kqtokenKey = result.Content.ReadAsAsync<KQTokenKey>().Result;
						ApiKey apikey = kqtokenKey.APIKey;
						this._log.Trace("username:{0}", this.username);
						this._log.Trace("Mật khẩu:{0}", this.password);
						this._log.Trace("Nhận đc token key:{0}", apikey.token);
						this._log.Trace("mã nhận đc yêu cầu token:{0}", kqtokenKey.maKetQua);
						maketqua = kqtokenKey.maKetQua;
						token = apikey.token;
						result2 = true;
					}
					else
					{
						this._log.Trace("Tên đăng nhập hoặc mật khẩu không đúng");
						result2 = false;
					}
				}
			}
			catch (Exception value)
			{
				this._log.Trace<Exception>(value);
				result2 = false;
			}
			return result2;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00002F0C File Offset: 0x0000110C
		private bool KiemTraMangInternet()
		{
			try
			{
				this._log.Trace("url kiểm tra cổng:{0}", "egw.baohiemxahoi.gov.vn");
				Ping ping = new Ping();
				PingReply pingReply = ping.Send("egw.baohiemxahoi.gov.vn", 100);
				this._log.Trace("url:{0}", this.url);
				if (pingReply != null && pingReply.Status == IPStatus.Success)
				{
					return true;
				}
			}
			catch (Exception)
			{
				return false;
			}
			return false;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00002F98 File Offset: 0x00001198
		public string lienthong_themmoidonthuoc(RequestMethod method, don_thuoc objDonThuoc)
		{
			string result;
			try
			{
				if (!this.KiemTraMangInternet())
				{
					this._log.Trace("may chu khong duoc ket noi den internet. De thuc hien duoc viec lien thong can co mang internet. Thanks.");
					result = null;
				}
				else
				{
					this._log.Trace("Bat dau them moi don thuoc");
					string text = "";
					string text2 = "";
					if (!this.GetTokenKey(ref text2, ref text))
					{
						result = null;
					}
					else
					{
						string text3 = JsonConvert.SerializeObject(objDonThuoc);
						this._log.Trace(text3);
						using (HttpClient httpClient = new HttpClient())
						{
							httpClient.BaseAddress = new Uri(this.url);
							httpClient.DefaultRequestHeaders.Accept.Clear();
							httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
							this._log.Trace("Đường dẫn :{0}", text);
							HttpResponseMessage result2 = httpClient.PostAsJsonAsync("api/lien_thong/don_thuoc" + text, text3).Result;
							if (result2.IsSuccessStatusCode)
							{
								string result3 = result2.Content.ReadAsStringAsync().Result;
								this._log.Trace(result3);
								result = result3;
							}
							else
							{
								result = null;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				this._log.Trace(ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00003138 File Offset: 0x00001338
		public string lienthong_capnhatdonthuoc(RequestMethod method, don_thuoc objDonThuoc)
		{
			string result;
			try
			{
				if (!this.KiemTraMangInternet())
				{
					this._log.Trace("may chu khong duoc ket noi den internet. De thuc hien duoc viec lien thong can co mang internet. Thanks.");
					result = null;
				}
				else
				{
					this._log.Trace("Bat dau cap nhat don thuoc");
					string text = "";
					string text2 = "";
					if (!this.GetTokenKey(ref text2, ref text))
					{
						result = null;
					}
					else
					{
						string text3 = JsonConvert.SerializeObject(objDonThuoc);
						this._log.Trace(text3);
						using (HttpClient httpClient = new HttpClient())
						{
							httpClient.BaseAddress = new Uri(this.url);
							httpClient.DefaultRequestHeaders.Accept.Clear();
							httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
							this._log.Trace("Đường dẫn :{0}", text);
							HttpResponseMessage result2 = httpClient.PutAsJsonAsync("api/lien_thong/don_thuoc" + text, text3).Result;
							if (result2.IsSuccessStatusCode)
							{
								string result3 = result2.Content.ReadAsStringAsync().Result;
								this._log.Trace(result3);
								result = result3;
							}
							else
							{
								result = null;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				this._log.Trace(ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000032D8 File Offset: 0x000014D8
		public string lienthong_xoadonthuoc(RequestMethod method, string ma_co_so, string ma_don_thuoc)
		{
			string result;
			try
			{
				if (!this.KiemTraMangInternet())
				{
					this._log.Trace("may chu khong duoc ket noi den internet. De thuc hien duoc viec lien thong can co mang internet. Thanks.");
					result = null;
				}
				else
				{
					this._log.Trace("Bat dau cap nhat don thuoc");
					string text = "";
					string text2 = "";
					if (!this.GetTokenKey(ref text2, ref text))
					{
						result = null;
					}
					else
					{
						using (HttpClient httpClient = new HttpClient())
						{
							httpClient.BaseAddress = new Uri(this.url);
							httpClient.DefaultRequestHeaders.Accept.Clear();
							httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
							this._log.Trace("Đường dẫn :{0}", text);
							HttpResponseMessage result2 = httpClient.DeleteAsync(string.Format("api/lien_thong/don_thuoc/{0}/{1}", ma_co_so, ma_don_thuoc) + text).Result;
							if (result2.IsSuccessStatusCode)
							{
								string result3 = result2.Content.ReadAsStringAsync().Result;
								this._log.Trace(result3);
								result = result3;
							}
							else
							{
								result = null;
							}
						}
					}
				}
			}
			catch (Exception value)
			{
				this._log.Trace<Exception>(value);
				result = null;
			}
			return result;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00003458 File Offset: 0x00001658
		public string lienthong_themmoihoadon(RequestMethod method, don_thuoc objDonThuoc)
		{
			string result;
			try
			{
				if (!this.KiemTraMangInternet())
				{
					this._log.Trace("may chu khong duoc ket noi den internet. De thuc hien duoc viec lien thong can co mang internet. Thanks.");
					result = null;
				}
				else
				{
					this._log.Trace("Bat dau them moi don thuoc");
					string text = "";
					string text2 = "";
					if (!this.GetTokenKey(ref text2, ref text))
					{
						result = null;
					}
					else
					{
						string text3 = JsonConvert.SerializeObject(objDonThuoc);
						this._log.Trace(text3);
						using (HttpClient httpClient = new HttpClient())
						{
							httpClient.BaseAddress = new Uri(this.url);
							httpClient.DefaultRequestHeaders.Accept.Clear();
							httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
							this._log.Trace("Đường dẫn :{0}", text);
							HttpResponseMessage result2 = httpClient.PostAsJsonAsync("api/lien_thong/don_thuoc" + text, text3).Result;
							if (result2.IsSuccessStatusCode)
							{
								string result3 = result2.Content.ReadAsStringAsync().Result;
								this._log.Trace(result3);
								result = result3;
							}
							else
							{
								result = null;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				this._log.Trace(ex.Message);
				result = null;
			}
			return result;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000035F8 File Offset: 0x000017F8
		public string lienthong_themmoiphieunhap(RequestMethod method, phieu_nhap objPhieuNhap)
		{
			string result;
			try
			{
				if (!this.KiemTraMangInternet())
				{
					this._log.Trace("may chu khong duoc ket noi den internet. De thuc hien duoc viec lien thong can co mang internet. Thanks.");
					result = null;
				}
				else
				{
					this._log.Trace("bat dau them moi phieu nhap");
					string text = "";
					string text2 = "";
					if (!this.GetTokenKey(ref text2, ref text))
					{
						result = null;
					}
					else
					{
						string text3 = JsonConvert.SerializeObject(objPhieuNhap);
						this._log.Trace(text3);
						using (HttpClient httpClient = new HttpClient())
						{
							httpClient.BaseAddress = new Uri(this.url);
							httpClient.DefaultRequestHeaders.Accept.Clear();
							httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
							this._log.Trace("Đường dẫn :{0}", text);
							HttpResponseMessage result2 = httpClient.PostAsJsonAsync("api/lien_thong/phieu_nhap" + text, text3).Result;
							if (result2.IsSuccessStatusCode)
							{
								string result3 = result2.Content.ReadAsStringAsync().Result;
								this._log.Trace(result3);
								result = result3;
							}
							else
							{
								result = null;
							}
						}
					}
				}
			}
			catch (Exception value)
			{
				this._log.Trace<Exception>(value);
				result = null;
			}
			return result;
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00003794 File Offset: 0x00001994
		public string lienthong_capnhatphieunhap(RequestMethod method, phieu_nhap objPhieuNhap)
		{
			string result;
			try
			{
				if (!this.KiemTraMangInternet())
				{
					this._log.Trace("may chu khong duoc ket noi den internet. De thuc hien duoc viec lien thong can co mang internet. Thanks.");
					result = null;
				}
				else
				{
					this._log.Trace("Bat dau cap nhat phieu nhap");
					string text = "";
					string text2 = "";
					if (!this.GetTokenKey(ref text2, ref text))
					{
						result = null;
					}
					else
					{
						string text3 = JsonConvert.SerializeObject(objPhieuNhap);
						this._log.Trace(text3);
						using (HttpClient httpClient = new HttpClient())
						{
							httpClient.BaseAddress = new Uri(this.url);
							httpClient.DefaultRequestHeaders.Accept.Clear();
							httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
							this._log.Trace("Đường dẫn :{0}", text);
							HttpResponseMessage result2 = httpClient.PutAsJsonAsync("api/lien_thong/phieu_nhap" + text, text3).Result;
							if (result2.IsSuccessStatusCode)
							{
								string result3 = result2.Content.ReadAsStringAsync().Result;
								this._log.Trace(result3);
								result = result3;
							}
							else
							{
								result = null;
							}
						}
					}
				}
			}
			catch (Exception value)
			{
				this._log.Trace<Exception>(value);
				result = null;
			}
			return result;
		}

		// Token: 0x04000055 RID: 85
		private string url = string.Empty;

		// Token: 0x04000056 RID: 86
		private string username = "";

		// Token: 0x04000057 RID: 87
		private string password = "";

		// Token: 0x04000058 RID: 88
		private Logger _log;
	}
}
