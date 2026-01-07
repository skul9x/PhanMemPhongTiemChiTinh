using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace CheckHoSoThongTuyen
{
	// Token: 0x02000002 RID: 2
	public class CheckCard
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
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

		// Token: 0x06000002 RID: 2 RVA: 0x000020E4 File Offset: 0x000002E4
		public void CheckTheThongTuyen(string maThe, string hoTen, string ngaySinh, short gioiTinh, string maCskcb, string ngayBd, string ngayKt, string userName, string passWord, ref string messge, ref string maloi, ref KQChiTietThe thongtin)
		{
			using (HttpClient client = new HttpClient())
			{
				client.BaseAddress = new Uri("http://egw.baohiemxahoi.gov.vn/");
				client.DefaultRequestHeaders.Accept.Clear();
				client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
				string password = CheckCard.CreateMd5(passWord);
				ApiToken apiToken = new ApiToken();
				apiToken.username = userName;
				apiToken.password = password;
				Dictionary<string, string> values = new Dictionary<string, string>
				{
					{
						"username",
						userName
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
							userName,
							password
						});
						HttpResponseMessage response2 = clientPush.PostAsJsonAsync("api/egw/KQNhanLichSuKCB595?" + data2, new ApiTheBHYT
						{
							maThe = maThe,
							hoTen = hoTen,
							ngaySinh = ngaySinh,
							gioiTinh = gioiTinh,
							maCSKCB = maCskcb,
							ngayBD = ngayBd,
							ngayKT = ngayKt
						}).Result;
						if (response2.IsSuccessStatusCode)
						{
							string result = response2.Content.ReadAsStringAsync().Result;
							try
							{
								KQNhanLichSuKCB kqua = JsonConvert.DeserializeObject<KQNhanLichSuKCB>(result);
								thongtin = JsonConvert.DeserializeObject<KQChiTietThe>(result);
								maloi = kqua.maKetQua;
								string maKetQua = kqua.maKetQua;
								switch (maKetQua)
								{
								case "000":
									messge = "Thông tin thẻ chính xác!";
									goto IL_4C5;
								case "001":
									messge = "Thẻ do BHXH Bộ Quốc Phòng quản lý, đề nghị kiểm tra thẻ và thông tin giấy tờ tùy thân!";
									goto IL_4C5;
								case "002":
									messge = "Thẻ do BHXH Bộ Công An quản lý, đề nghị kiểm tra thẻ và thông tin giấy tờ tùy thân!";
									goto IL_4C5;
								case "010":
									messge = "Thẻ hết giá trị sử dụng!";
									goto IL_4C5;
								case "051":
									messge = "Mã thẻ không đúng!";
									goto IL_4C5;
								case "052":
									messge = "Mã tỉnh cấp thẻ(kí tự thứ 4, 5 của mã thẻ) không đúng!";
									goto IL_4C5;
								case "053":
									messge = "Mã quyền lợi thẻ(kí tự thứ 3 của mã thẻ) không đúng!";
									goto IL_4C5;
								case "050":
									messge = "Không thấy thông tin thẻ BHYT!";
									goto IL_4C5;
								case "060":
									messge = "Thẻ sai họ tên";
									goto IL_4C5;
								case "061":
									messge = "Thẻ sai họ tên(đúng kí tự đầu)!";
									goto IL_4C5;
								case "070":
									messge = "Thẻ sai ngày sinh!";
									goto IL_4C5;
								case "080":
									messge = "Thẻ sai giới tính";
									goto IL_4C5;
								case "090":
									messge = "Thẻ sai nơi đăng ký KCB ban đầu!";
									goto IL_4C5;
								case "100":
									messge = "Lỗi khi lấy dữ liệu sổ thẻ!";
									goto IL_4C5;
								case "101":
									messge = "Lỗi server";
									goto IL_4C5;
								case "110":
									messge = "Thẻ đã thu hồi!";
									goto IL_4C5;
								case "120":
									messge = "Thẻ đã báo giảm!";
									goto IL_4C5;
								case "121":
									messge = "TThẻ đã báo giảm. Giảm chuyển ngoại tỉnh";
									goto IL_4C5;
								case "122":
									messge = "Thẻ đã báo giảm. Giảm chuyển nội tỉnh";
									goto IL_4C5;
								case "123":
									messge = "Thẻ đã báo giảm. Thu hồi do tăng lại cùng đơn vị!";
									goto IL_4C5;
								case "124":
									messge = "Thẻ đã báo giảm. Ngừng tham gia!";
									goto IL_4C5;
								case "130":
									messge = "Trẻ em không xuất trình thẻ";
									goto IL_4C5;
								}
								messge = "Mã thẻ không có trong dữ liệu thẻ!";
								IL_4C5:;
							}
							catch (Exception ex)
							{
								MessageBox.Show("Lỗi không xác thực" + ex.Message, "Thông Báo");
							}
						}
					}
				}
			}
		}
	}
}
