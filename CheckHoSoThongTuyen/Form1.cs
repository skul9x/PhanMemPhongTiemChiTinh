using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace CheckHoSoThongTuyen
{
	// Token: 0x02000003 RID: 3
	public partial class Form1 : Form
	{
		// Token: 0x06000004 RID: 4 RVA: 0x00002660 File Offset: 0x00000860
		public Form1()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000267C File Offset: 0x0000087C
		private static string CreateMd5(string input)
		{
			string result;
			using (MD5 md5 = MD5.Create())
			{
				byte[] inputBytes = Encoding.ASCII.GetBytes(input);
				byte[] hashBytes = md5.ComputeHash(inputBytes);
				StringBuilder sb = new StringBuilder();
				for (int i = 0; i < hashBytes.Length; i++)
				{
					sb.Append(hashBytes[i].ToString("X2"));
				}
				result = sb.ToString();
			}
			return result;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002778 File Offset: 0x00000978
		private static void TestNhanHoSoKcbChiTiet(long id)
		{
			using (HttpClient client = new HttpClient())
			{
				client.BaseAddress = new Uri("http://egw.baohiemxahoi.gov.vn/");
				client.DefaultRequestHeaders.Accept.Clear();
				client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
				string username = "01010_BV";
				string password = Form1.CreateMd5("tckt1234");
				ApiToken apiToken = new ApiToken();
				apiToken.username = username;
				apiToken.password = password;
				Dictionary<string, string> values = new Dictionary<string, string>
				{
					{
						"username",
						username
					},
					{
						"password",
						password
					}
				};
				FormUrlEncodedContent content = new FormUrlEncodedContent(values);
				HttpResponseMessage response = client.PostAsync("api/token/take", content).Result;
				if (response.IsSuccessStatusCode)
				{
					KQPhienLamViec plv = response.Content.ReadAsAsync<KQPhienLamViec>().Result;
					ApiKey key = plv.APIKey;
					using (HttpClient clientPush = new HttpClient())
					{
						clientPush.BaseAddress = new Uri("http://egw.baohiemxahoi.gov.vn/");
						clientPush.DefaultRequestHeaders.Accept.Clear();
						clientPush.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
						string data2 = string.Format("token={0}&id_token={1}&username={2}&password={3}&maHoSo={4}", new object[]
						{
							key.access_token,
							key.id_token,
							username,
							password,
							id
						});
						HttpResponseMessage response2 = clientPush.PostAsJsonAsync("api/egw/nhanHoSoKCBChiTiet?" + data2, new
						{

						}).Result;
						if (response2.IsSuccessStatusCode)
						{
							string result = response2.Content.ReadAsStringAsync().Result;
							try
							{
								KQNhanHoSoKCBChiTiet kqua = JsonConvert.DeserializeObject<KQNhanHoSoKCBChiTiet>(result);
								if (kqua.maKetQua == "200")
								{
									HoSoKCBChiTiet kq = kqua.hoSoKCB;
								}
							}
							catch (Exception ex)
							{
								throw;
							}
						}
					}
				}
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000029EC File Offset: 0x00000BEC
		private void button1_Click(object sender, EventArgs e)
		{
			using (HttpClient client = new HttpClient())
			{
				client.BaseAddress = new Uri("http://egw.baohiemxahoi.gov.vn/");
				client.DefaultRequestHeaders.Accept.Clear();
				client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
				string username = "01010_BV";
				string password = Form1.CreateMd5("tckt1234");
				ApiToken apiToken = new ApiToken();
				apiToken.username = username;
				apiToken.password = password;
				Dictionary<string, string> values = new Dictionary<string, string>
				{
					{
						"username",
						username
					},
					{
						"password",
						password
					}
				};
				FormUrlEncodedContent content = new FormUrlEncodedContent(values);
				HttpResponseMessage response = client.PostAsync("api/token/take", content).Result;
				if (response.IsSuccessStatusCode)
				{
					KQPhienLamViec plv = response.Content.ReadAsAsync<KQPhienLamViec>().Result;
					ApiKey key = plv.APIKey;
					using (HttpClient clientPush = new HttpClient())
					{
						clientPush.BaseAddress = new Uri("http://egw.baohiemxahoi.gov.vn/");
						clientPush.DefaultRequestHeaders.Accept.Clear();
						clientPush.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
						string data2 = string.Format("token={0}&id_token={1}&username={2}&password={3}", new object[]
						{
							key.access_token,
							key.id_token,
							username,
							password
						});
						HttpResponseMessage response2 = clientPush.PostAsJsonAsync("api/egw/nhanLichSuKCB?" + data2, new ApiTheBHYT
						{
							maThe = "HT2010600108610",
							hoTen = "VŨ THỊ THE",
							ngaySinh = "01/01/1946",
							gioiTinh = 2,
							maCSKCB = "01010",
							ngayBD = "01/01/2016",
							ngayKT = "31/12/2019"
						}).Result;
						if (response2.IsSuccessStatusCode)
						{
							string result = response2.Content.ReadAsStringAsync().Result;
							try
							{
								KQNhanLichSuKCB kqua = JsonConvert.DeserializeObject<KQNhanLichSuKCB>(result);
								if (kqua.maKetQua == "00")
								{
									this.dataGridView1.DataSource = kqua.dsLichSuKCB;
								}
							}
							catch (Exception ex)
							{
								Console.WriteLine(ex.Message);
								Console.ReadLine();
							}
						}
					}
				}
			}
		}
	}
}
