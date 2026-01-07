using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace \u0007\u0004\u0002
{
	// Token: 0x020000AF RID: 175
	internal class \u001A\u0004\u0002
	{
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x00035564 File Offset: 0x00031D64
		// (set) Token: 0x060006AE RID: 1710 RVA: 0x0003556C File Offset: 0x00031D6C
		internal string ProductCode
		{
			get
			{
				return this.\u0005;
			}
			set
			{
				if (string.IsNullOrEmpty(value) || value.Length != 2)
				{
					throw new ArgumentException();
				}
				if (value != this.ProductCode)
				{
					this.\u0005 = value;
					this.\u0014 = null;
				}
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x000355A4 File Offset: 0x00031DA4
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x000355AC File Offset: 0x00031DAC
		internal int Quarter
		{
			get
			{
				return this.\u0006;
			}
			set
			{
				if (value < 1 || value > 3)
				{
					throw new ArgumentException();
				}
				if (value != this.Quarter)
				{
					this.\u0006 = value;
					this.\u0014 = null;
				}
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x000355D4 File Offset: 0x00031DD4
		// (set) Token: 0x060006B2 RID: 1714 RVA: 0x000355DC File Offset: 0x00031DDC
		internal int Year
		{
			get
			{
				return this.\u0007;
			}
			set
			{
				if (value < 0 || value > 99)
				{
					throw new ArgumentException();
				}
				if (value != this.\u0007)
				{
					this.\u0007 = value;
					this.\u0014 = null;
				}
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x00035604 File Offset: 0x00031E04
		// (set) Token: 0x060006B4 RID: 1716 RVA: 0x0003560C File Offset: 0x00031E0C
		internal string OrderCode
		{
			get
			{
				return this.\u0008;
			}
			set
			{
				if (value == null || value.Length != 2)
				{
					throw new ArgumentException();
				}
				if (value != this.OrderCode)
				{
					this.\u0008 = value;
					this.\u0014 = null;
				}
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x0003563C File Offset: 0x00031E3C
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x00035644 File Offset: 0x00031E44
		internal string VendorCode
		{
			get
			{
				return this.\u000E;
			}
			set
			{
				if (value == null || value.Length != 3)
				{
					throw new ArgumentException();
				}
				if (value != this.VendorCode)
				{
					this.\u000E = value;
					this.\u0014 = null;
				}
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x00035674 File Offset: 0x00031E74
		// (set) Token: 0x060006B8 RID: 1720 RVA: 0x0003567C File Offset: 0x00031E7C
		internal int Serial
		{
			get
			{
				return this.\u0011;
			}
			set
			{
				if (value < 0 || value > 999999)
				{
					throw new ArgumentException();
				}
				if (value != this.Serial)
				{
					this.\u0011 = value;
					this.\u0014 = null;
				}
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060006B9 RID: 1721 RVA: 0x000356A8 File Offset: 0x00031EA8
		// (set) Token: 0x060006BA RID: 1722 RVA: 0x000356B0 File Offset: 0x00031EB0
		internal string UserName
		{
			get
			{
				return this.\u000F;
			}
			set
			{
				this.\u000F = ((value == null) ? string.Empty : value.Replace('\t', ' '));
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x000356CC File Offset: 0x00031ECC
		// (set) Token: 0x060006BC RID: 1724 RVA: 0x000356D4 File Offset: 0x00031ED4
		internal string CompanyName
		{
			get
			{
				return this.\u0010;
			}
			set
			{
				this.\u0010 = ((value == null) ? string.Empty : value.Replace('\t', ' '));
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x000356F0 File Offset: 0x00031EF0
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x0003586C File Offset: 0x0003206C
		internal string Key
		{
			get
			{
				if (this.\u0014 != null)
				{
					return this.\u0014;
				}
				string text = string.Format("{0}{1}{2:00}{3}", new object[]
				{
					this.ProductCode,
					this.Quarter,
					this.Year,
					this.OrderCode
				});
				string text2 = string.Format("{0:000000}", this.Serial);
				this.\u0014 = string.Format("{0}{1}{2}{3}", new object[]
				{
					text,
					\u001A\u0004\u0002.\u001B\u0006\u0002(text, text2),
					text2,
					this.VendorCode
				});
				string text3 = \u001A\u0004\u0002.\u001D\u0006\u0002(4);
				string arg = \u001A\u0004\u0002.\u001B\u0006\u0002(this.\u0014, text3);
				int num = ((text3[0] & '\u0001') != '\0') ? 1 : 3;
				this.\u0014 += string.Format("{0}{1}{2}", text3.Substring(0, num), arg, text3.Substring(num));
				this.\u0014 = string.Format("{0}-{1}-{2}-{3}-{4}", new object[]
				{
					this.\u0014.Substring(0, 7),
					this.\u0014.Substring(7, 2),
					this.\u0014.Substring(9, 6),
					this.\u0014.Substring(15, 2),
					this.\u0014.Substring(17)
				});
				return this.\u0014;
			}
			set
			{
				if (!Regex.IsMatch(value, "[A-Za-z0-9]{2}[0-9]{3}[A-Za-z0-9]{2}-[A-Za-z0-9]{2}-[0-9]{6}-[A-Za-z0-9]{2}-[A-Za-z0-9]{7}"))
				{
					throw new ArgumentException("Invalid Serial Number.");
				}
				string text = value.Replace("-", string.Empty);
				string text2 = \u001A\u0004\u0002.\u001B\u0006\u0002(text.Substring(0, 7), text.Substring(9, 6));
				if (text2 != text.Substring(7, 2))
				{
					throw new ArgumentException("Invalid Serial Number.");
				}
				string text3 = text.Substring(18, 6);
				int num = ((text3[0] & '\u0001') != '\0') ? 1 : 3;
				text2 = text3.Substring(num, 2);
				text3 = text3.Substring(0, num) + text3.Substring(num + 2);
				if (\u001A\u0004\u0002.\u001B\u0006\u0002(text.Substring(0, 18), text3) != text2)
				{
					throw new ArgumentException("Invalid Serial Number.");
				}
				this.ProductCode = text.Substring(0, 2);
				this.Quarter = int.Parse(text.Substring(2, 1));
				this.Year = int.Parse(text.Substring(3, 2));
				this.OrderCode = text.Substring(5, 2);
				this.Serial = int.Parse(text.Substring(9, 6));
				this.VendorCode = text.Substring(15, 3);
				this.\u0014 = value;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x0003599C File Offset: 0x0003219C
		internal bool HasActualKey
		{
			get
			{
				return !string.IsNullOrEmpty(this.\u0014);
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x000359AC File Offset: 0x000321AC
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x00035A08 File Offset: 0x00032208
		internal string RuntimeKey
		{
			get
			{
				Random random = new Random();
				string plainText = string.Format("{0}\t{1}\t{2}\t{3}", new object[]
				{
					this.ProductCode,
					this.UserName,
					this.CompanyName,
					random.Next(255)
				});
				return \u001A\u0004\u0002.\u001E\u0006\u0002(plainText);
			}
			set
			{
				string text = \u001A\u0004\u0002.\u001F\u0006\u0002(value);
				if (text != null)
				{
					string[] array = text.Split(new char[]
					{
						'\t'
					});
					if (array.Length == 4 && array[0].Length == 2)
					{
						this.ProductCode = array[0];
						this.UserName = array[1];
						this.CompanyName = array[2];
						return;
					}
				}
				byte[] bytes = Convert.FromBase64String(value);
				text = Encoding.Unicode.GetString(bytes);
				text = \u001A\u0004\u0002.\u0081\u0006\u0002(text, "86525597");
				if (text != null)
				{
					this.ProductCode = text.Substring(0, 2);
					return;
				}
				throw new Exception("Invalid Runtime Key.");
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x00035A9C File Offset: 0x0003229C
		// (set) Token: 0x060006C3 RID: 1731 RVA: 0x00035AA4 File Offset: 0x000322A4
		internal Guid ProductGuid
		{
			get
			{
				return this.\u0012;
			}
			set
			{
				this.\u0012 = value;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x00035AB0 File Offset: 0x000322B0
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x00035AB8 File Offset: 0x000322B8
		internal bool IsExpired
		{
			get
			{
				return this.\u0013;
			}
			set
			{
				this.\u0013 = value;
			}
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00035AC4 File Offset: 0x000322C4
		internal void \u000F\u0006\u0002(Type type)
		{
			Assembly assembly = type.Assembly;
			string[] array = assembly.FullName.Split(new char[]
			{
				','
			})[1].Split(new char[]
			{
				'='
			})[1].Split(new char[]
			{
				'.'
			});
			string text = array[2];
			int num;
			int num2;
			if (int.TryParse(text.Substring(0, 4), out num) && int.TryParse(text.Substring(4, 1), out num2))
			{
				int num3 = (2000 + this.Year + 1) * 10 + this.Quarter;
				int num4 = num * 10 + num2;
				this.IsExpired = (num4 > num3);
				return;
			}
			this.IsExpired = true;
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00035B80 File Offset: 0x00032380
		internal static \u001A\u0004\u0002 \u0010\u0006\u0002(string encryptedStringAsInRegistry)
		{
			string[] array = \u001A\u0004\u0002.\u001F\u0006\u0002(encryptedStringAsInRegistry).Split(new char[]
			{
				'\t'
			});
			\u001A\u0004\u0002 result;
			try
			{
				result = new \u001A\u0004\u0002
				{
					Key = array[0],
					UserName = array[1],
					CompanyName = array[2]
				};
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00035BE4 File Offset: 0x000323E4
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x00035C5C File Offset: 0x0003245C
		internal string ShortKey
		{
			get
			{
				string text = string.Format("{0}{1}{2:00}{3}", new object[]
				{
					this.ProductCode,
					this.Quarter,
					this.Year,
					this.OrderCode
				});
				string text2 = string.Format("{0:000000}", this.Serial);
				return string.Format("{0}-{1}-{2}", text, \u001A\u0004\u0002.\u001B\u0006\u0002(text, text2), text2);
			}
			set
			{
				if (!Regex.IsMatch(value, "[A-Za-z0-9]{2}[0-9]{5}-[A-Za-z0-9]{2}-[0-9]{6}"))
				{
					throw new ArgumentException("Invalid Serial Number.");
				}
				this.ProductCode = value.Substring(0, 2);
				this.Quarter = int.Parse(value.Substring(2, 1));
				this.Year = int.Parse(value.Substring(3, 2));
				this.OrderCode = value.Substring(5, 2);
				this.Serial = int.Parse(value.Substring(11));
				string fp = string.Format("{0}{1}{2:00}{3}", new object[]
				{
					this.ProductCode,
					this.Quarter,
					this.Year,
					this.OrderCode
				});
				string lp = string.Format("{0:000000}", this.Serial);
				string a = \u001A\u0004\u0002.\u001B\u0006\u0002(fp, lp);
				if (a != value.Substring(8, 2))
				{
					throw new ArgumentException("Invalid Serial Number.");
				}
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x00035D50 File Offset: 0x00032550
		internal Guid ProductGuidPlusOne
		{
			get
			{
				return \u001A\u0004\u0002.\u0014\u0006\u0002(this.ProductGuid);
			}
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00035D60 File Offset: 0x00032560
		private static Guid \u0014\u0006\u0002(Guid guid)
		{
			string text = guid.ToString();
			string s = text.Substring(0, 8);
			uint num = uint.Parse(s, NumberStyles.AllowHexSpecifier);
			text = ((num <= uint.MaxValue) ? (num + 1U) : (num - 1U)).ToString("x8") + text.Substring(8);
			return new Guid(text);
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x00035DBC File Offset: 0x000325BC
		internal bool IsInstalled
		{
			get
			{
				return \u001A\u0004\u0002.\u0016\u0006\u0002(this.ProductGuid) != null;
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00035DD0 File Offset: 0x000325D0
		internal static \u001A\u0004\u0002 \u0016\u0006\u0002(Type type)
		{
			\u001A\u0004\u0002 result = null;
			List<Guid> list = new List<Guid>();
			foreach (object att in type.Assembly.GetCustomAttributes(true))
			{
				\u001A\u0004\u0002.\u0017\u0006\u0002(list, att);
			}
			foreach (object att2 in type.GetCustomAttributes(true))
			{
				\u001A\u0004\u0002.\u0017\u0006\u0002(list, att2);
			}
			foreach (Guid guid in list)
			{
				try
				{
					\u001A\u0004\u0002 u001A_u0004_u = \u001A\u0004\u0002.\u0016\u0006\u0002(guid);
					if (u001A_u0004_u != null)
					{
						u001A_u0004_u.\u000F\u0006\u0002(type);
						if (!u001A_u0004_u.IsExpired)
						{
							return u001A_u0004_u;
						}
						result = u001A_u0004_u;
					}
				}
				catch
				{
					Trace.WriteLine("found invalid product guid, check C1ProductInfoAttribute!");
				}
			}
			return result;
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00035EC0 File Offset: 0x000326C0
		private static void \u0017\u0006\u0002(List<Guid> licenseGuids, object att)
		{
			string text = \u001A\u0004\u0002.\u0018\u0006\u0002(att);
			if (text != null)
			{
				try
				{
					licenseGuids.Add(new Guid(text));
				}
				catch
				{
				}
			}
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00035EF8 File Offset: 0x000326F8
		private static string \u0018\u0006\u0002(object att)
		{
			Type type = att.GetType();
			if (type.Name == "C1ProductInfoAttribute")
			{
				try
				{
					return (string)type.GetProperty("ProductGUID").GetValue(att, null);
				}
				catch
				{
				}
			}
			return null;
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00035F50 File Offset: 0x00032750
		internal static \u001A\u0004\u0002 \u0016\u0006\u0002(Guid guid)
		{
			using (RegistryKey registryKey = Registry.ClassesRoot.OpenSubKey("Licenses"))
			{
				\u001A\u0004\u0002 u001A_u0004_u = \u001A\u0004\u0002.\u0016\u0006\u0002(guid, registryKey);
				if (u001A_u0004_u == null)
				{
					u001A_u0004_u = \u001A\u0004\u0002.\u0019\u0006\u0002(guid, registryKey);
				}
				if (u001A_u0004_u != null)
				{
					return u001A_u0004_u;
				}
			}
			if (IntPtr.Size > 4)
			{
				using (RegistryKey registryKey2 = Registry.LocalMachine.OpenSubKey("Software\\Wow6432Node\\Classes\\Licenses"))
				{
					\u001A\u0004\u0002 u001A_u0004_u2 = \u001A\u0004\u0002.\u0016\u0006\u0002(guid, registryKey2);
					if (u001A_u0004_u2 == null)
					{
						u001A_u0004_u2 = \u001A\u0004\u0002.\u0019\u0006\u0002(guid, registryKey2);
					}
					if (u001A_u0004_u2 != null)
					{
						return u001A_u0004_u2;
					}
				}
			}
			return null;
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00035FF4 File Offset: 0x000327F4
		private static \u001A\u0004\u0002 \u0016\u0006\u0002(Guid guid, RegistryKey key)
		{
			if (key == null)
			{
				return null;
			}
			\u001A\u0004\u0002 u001A_u0004_u = new \u001A\u0004\u0002();
			u001A_u0004_u.ProductGuid = guid;
			using (RegistryKey registryKey = key.OpenSubKey(guid.ToString(), false))
			{
				if (registryKey != null)
				{
					try
					{
						string text = registryKey.GetValue("0") as string;
						if (text != null)
						{
							text = \u001A\u0004\u0002.\u001F\u0006\u0002(text);
							string[] array = text.Split(new char[]
							{
								'\t'
							});
							u001A_u0004_u.Key = array[0];
							u001A_u0004_u.UserName = array[1];
							u001A_u0004_u.CompanyName = array[2];
							return u001A_u0004_u;
						}
					}
					catch
					{
					}
				}
			}
			return null;
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x000360B0 File Offset: 0x000328B0
		private static \u001A\u0004\u0002 \u0019\u0006\u0002(Guid guid, RegistryKey key)
		{
			if (key == null)
			{
				return null;
			}
			\u001A\u0004\u0002 u001A_u0004_u = new \u001A\u0004\u0002();
			u001A_u0004_u.ProductGuid = guid;
			using (RegistryKey registryKey = key.OpenSubKey(\u001A\u0004\u0002.\u0014\u0006\u0002(guid).ToString(), false))
			{
				if (registryKey != null)
				{
					try
					{
						byte[] array = registryKey.GetValue("1") as byte[];
						if (array != null)
						{
							string text = \u001A\u0004\u0002.\u0081\u0006\u0002(array);
							if (text != null)
							{
								\u001A\u0004\u0002.\u001A\u0006\u0002(u001A_u0004_u, text);
								return u001A_u0004_u;
							}
						}
					}
					catch
					{
					}
				}
			}
			using (RegistryKey registryKey2 = key.OpenSubKey(guid.ToString(), false))
			{
				if (registryKey2 != null)
				{
					try
					{
						string text2 = registryKey2.GetValue(string.Empty) as string;
						if (text2 != null)
						{
							text2 = \u001A\u0004\u0002.\u0081\u0006\u0002(text2);
							if (text2 != null)
							{
								\u001A\u0004\u0002.\u001A\u0006\u0002(u001A_u0004_u, text2);
								return u001A_u0004_u;
							}
						}
						byte[] array2 = registryKey2.GetValue("1") as byte[];
						if (array2 != null)
						{
							text2 = \u001A\u0004\u0002.\u0081\u0006\u0002(array2);
							if (text2 != null)
							{
								\u001A\u0004\u0002.\u001A\u0006\u0002(u001A_u0004_u, text2);
								return u001A_u0004_u;
							}
						}
					}
					catch
					{
					}
				}
			}
			return null;
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x000361F8 File Offset: 0x000329F8
		private static void \u001A\u0006\u0002(\u001A\u0004\u0002 pl, string keyValue)
		{
			if (keyValue[0] == '\u0004' && keyValue[1] == '\u0002')
			{
				keyValue = keyValue.Substring(2);
			}
			pl.ProductCode = keyValue.Substring(0, 2);
			pl.Year = int.Parse(keyValue.Substring(3, 2));
			pl.Quarter = Math.Min(3, int.Parse(keyValue.Substring(2, 1)));
			int num = (int)keyValue[5];
			int num2 = (int)keyValue[6 + num];
			pl.UserName = keyValue.Substring(6, num);
			pl.CompanyName = keyValue.Substring(7 + num, num2);
			string text = keyValue.Substring(7 + num + num2);
			if (text.Length > 0)
			{
				pl.OrderCode = text.Substring(2, 2);
				if (text.Length == 8 || text.Length == 14)
				{
					pl.VendorCode = text.Substring(5, 3);
				}
			}
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x000362D0 File Offset: 0x00032AD0
		private static string \u001B\u0006\u0002(string fp, string lp)
		{
			StringBuilder stringBuilder = new StringBuilder(fp);
			stringBuilder.Append(lp);
			StringBuilder stringBuilder2 = new StringBuilder();
			StringBuilder stringBuilder3 = \u001A\u0004\u0002.\u001C\u0006\u0002();
			for (int i = 0; i < 2; i++)
			{
				int num = 0;
				for (int j = 0; j < stringBuilder.Length; j++)
				{
					num += (j ^ i + 1) * (int)stringBuilder[j];
				}
				stringBuilder2.Append(stringBuilder3[num % stringBuilder3.Length]);
			}
			return stringBuilder2.ToString();
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00036348 File Offset: 0x00032B48
		private static StringBuilder \u001C\u0006\u0002()
		{
			StringBuilder stringBuilder = new StringBuilder("23456789ABCDEFGHJKLMNPQRSTUVWXY");
			int length = stringBuilder.Length;
			for (int i = 1; i < length; i++)
			{
				char value = stringBuilder[i - 1];
				int num = 0;
				for (int j = 1; j < length; j++)
				{
					if (i * j % length == 1)
					{
						num = j;
						break;
					}
				}
				if (i < num)
				{
					stringBuilder[i - 1] = stringBuilder[num - 1];
					stringBuilder[num - 1] = value;
				}
			}
			return stringBuilder;
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x000363C4 File Offset: 0x00032BC4
		private static string \u001D\u0006\u0002(int length)
		{
			StringBuilder stringBuilder = new StringBuilder(length);
			for (int i = 0; i < length; i++)
			{
				int num = Guid.NewGuid().GetHashCode() & int.MaxValue;
				int num2 = num % 35;
				stringBuilder.Append((num2 < 10) ? ((char)(num2 + 48)) : ((char)(num2 + 55)));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00036424 File Offset: 0x00032C24
		private static string \u001E\u0006\u0002(string plainText)
		{
			string result;
			using (Rijndael rijndael = Rijndael.Create())
			{
				using (ICryptoTransform cryptoTransform = rijndael.CreateEncryptor(\u001A\u0004\u0002.\u007F\u0006\u0002(), \u001A\u0004\u0002.\u007F\u0006\u0002()))
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						using (CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Write))
						{
							byte[] array = Encoding.UTF8.GetBytes(plainText);
							cryptoStream.Write(array, 0, array.Length);
							cryptoStream.FlushFinalBlock();
							array = memoryStream.ToArray();
							result = Convert.ToBase64String(array, 0, array.Length);
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x000364F0 File Offset: 0x00032CF0
		private static string \u001F\u0006\u0002(string cypher)
		{
			string result;
			try
			{
				byte[] buffer = Convert.FromBase64String(cypher);
				using (Rijndael rijndael = Rijndael.Create())
				{
					using (ICryptoTransform cryptoTransform = rijndael.CreateDecryptor(\u001A\u0004\u0002.\u007F\u0006\u0002(), \u001A\u0004\u0002.\u007F\u0006\u0002()))
					{
						using (MemoryStream memoryStream = new MemoryStream(buffer))
						{
							using (CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Read))
							{
								using (StreamReader streamReader = new StreamReader(cryptoStream))
								{
									result = streamReader.ReadToEnd();
								}
							}
						}
					}
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x000365CC File Offset: 0x00032DCC
		private static byte[] \u007F\u0006\u0002()
		{
			if (\u001A\u0004\u0002.\u0015 == null)
			{
				\u001A\u0004\u0002.\u0015 = Encoding.ASCII.GetBytes("ComponentOne LLC");
			}
			return \u001A\u0004\u0002.\u0015;
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x000365F0 File Offset: 0x00032DF0
		private static string \u0080\u0006\u0002(string s)
		{
			return \u001A\u0004\u0002.\u0080\u0006\u0002(s, \u001A\u0004\u0002.\u0088\u001C());
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00036600 File Offset: 0x00032E00
		private static string \u0081\u0006\u0002(string text)
		{
			if (!\u001A\u0004\u0002.\u0081\u0006\u0002(text, \u001A\u0004\u0002.\u0088\u001C(), out text))
			{
				return null;
			}
			return text;
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00036614 File Offset: 0x00032E14
		private static string \u0081\u0006\u0002(byte[] data)
		{
			string @string = Encoding.Unicode.GetString(data);
			return \u001A\u0004\u0002.\u0081\u0006\u0002(@string);
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00036634 File Offset: 0x00032E34
		private static string \u0088\u001C()
		{
			string text = "53087483046183F702FCF30639C89CB4";
			char[] array = text.ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				array[i] -= '-';
			}
			return new string(array);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0003666C File Offset: 0x00032E6C
		private static string \u0080\u0006\u0002(string s, string key)
		{
			if (s != null && s.Length > 0)
			{
				uint[] array = new uint[256];
				uint num = 0U;
				uint num2 = 0U;
				uint num3 = 6U;
				uint num4 = 0U;
				char[] array2 = new char[6];
				uint[] array3 = new uint[6];
				uint num5;
				for (num5 = 0U; num5 < 256U; num5 += 1U)
				{
					array[(int)((UIntPtr)num5)] = num5;
				}
				for (num5 = 0U; num5 < 256U; num5 += 1U)
				{
					uint num6 = array[(int)((UIntPtr)num5)];
					num2 = ((uint)key[(int)num] + array[(int)((UIntPtr)num5)] + num2 & 255U);
					array[(int)((UIntPtr)num5)] = array[(int)((UIntPtr)num2)];
					array[(int)((UIntPtr)num2)] = num6;
					num = (num + 1U) % (uint)key.Length;
				}
				uint num7;
				uint num8;
				\u001A\u0004\u0002.\u0082\u0006\u0002(s, out num7, out num8);
				array3[0] = (num7 & 255U);
				array3[1] = num7 >> 8;
				array3[2] = (num8 & 255U);
				array3[3] = (num8 >> 8 & 255U);
				array3[4] = (num8 >> 16 & 255U);
				array3[5] = num8 >> 24;
				array2[0] = (char)(array3[0] + 1U);
				array2[1] = (char)(array3[1] + 1U);
				array2[2] = (char)(array3[2] + 1U);
				array2[3] = (char)(array3[3] + 1U);
				array2[4] = (char)(array3[4] + 1U);
				array2[5] = (char)(array3[5] + 1U);
				for (num5 = 0U; num5 < 6U; num5 += 1U)
				{
					num = array[(int)((UIntPtr)(num5 + 1U))];
					num4 = (num + num4 & 255U);
					num2 = array[(int)((UIntPtr)num4)];
					array[(int)((UIntPtr)(num5 + 1U))] = num2;
					array[(int)((UIntPtr)num4)] = num;
					array2[(int)((UIntPtr)num5)] = (char)((uint)array2[(int)((UIntPtr)num5)] + array[(int)((UIntPtr)(num + num2 & 255U))]);
				}
				num = 0U;
				num2 = 0U;
				for (num5 = 0U; num5 < 256U; num5 += 1U)
				{
					uint num6 = array[(int)((UIntPtr)num5)];
					num2 = (array3[(int)((UIntPtr)num)] + array[(int)((UIntPtr)num5)] + num2 & 255U);
					array[(int)((UIntPtr)num5)] = array[(int)((UIntPtr)num2)];
					array[(int)((UIntPtr)num2)] = num6;
					num = (num + 1U) % 6U;
				}
				StringBuilder stringBuilder = new StringBuilder(s.Length);
				stringBuilder.Length = s.Length;
				num5 = 0U;
				while ((ulong)num5 < (ulong)((long)stringBuilder.Length))
				{
					num3 = (num3 + 1U & 255U);
					num = array[(int)((UIntPtr)num3)];
					num4 = (num + num4 & 255U);
					num2 = array[(int)((UIntPtr)num4)];
					array[(int)((UIntPtr)num3)] = num2;
					array[(int)((UIntPtr)num4)] = num;
					num = (num + num2 & 255U);
					uint num6 = (uint)s[(int)num5];
					if (num6 < 43776U)
					{
						stringBuilder[(int)num5] = (char)(num6 + array[(int)((UIntPtr)num)]);
					}
					else
					{
						if (num6 < 44032U)
						{
							throw new Exception("Invalid character found!");
						}
						stringBuilder[(int)num5] = (char)(num6 ^ array[(int)((UIntPtr)num)]);
					}
					num5 += 1U;
				}
				for (num5 = 0U; num5 < 256U; num5 += 1U)
				{
					array[(int)((UIntPtr)num5)] = 0U;
				}
				return new string(array2) + stringBuilder;
			}
			return string.Empty;
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00036910 File Offset: 0x00033110
		private static string \u0081\u0006\u0002(string cypherstr, string key)
		{
			string result;
			if (!\u001A\u0004\u0002.\u0081\u0006\u0002(cypherstr, key, out result))
			{
				return null;
			}
			return result;
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0003692C File Offset: 0x0003312C
		private static bool \u0081\u0006\u0002(string cypherstr, string key, out string s)
		{
			if (cypherstr != null && cypherstr.Length > 6)
			{
				uint[] array = new uint[256];
				uint num = 0U;
				uint num2 = 0U;
				uint num3 = 6U;
				uint num4 = 0U;
				uint[] array2 = new uint[6];
				uint num5;
				for (num5 = 0U; num5 < 256U; num5 += 1U)
				{
					array[(int)((UIntPtr)num5)] = num5;
				}
				for (num5 = 0U; num5 < 256U; num5 += 1U)
				{
					uint num6 = array[(int)((UIntPtr)num5)];
					num2 = ((uint)key[(int)num] + array[(int)((UIntPtr)num5)] + num2 & 255U);
					array[(int)((UIntPtr)num5)] = array[(int)((UIntPtr)num2)];
					array[(int)((UIntPtr)num2)] = num6;
					num = (num + 1U) % (uint)key.Length;
				}
				for (num5 = 0U; num5 < 6U; num5 += 1U)
				{
					num = array[(int)((UIntPtr)(num5 + 1U))];
					num4 = (num + num4 & 255U);
					num2 = array[(int)((UIntPtr)num4)];
					array[(int)((UIntPtr)(num5 + 1U))] = num2;
					array[(int)((UIntPtr)num4)] = num;
					array2[(int)((UIntPtr)num5)] = (uint)cypherstr[(int)num5] - array[(int)((UIntPtr)(num + num2 & 255U))] - 1U;
				}
				num = 0U;
				num2 = 0U;
				for (num5 = 0U; num5 < 256U; num5 += 1U)
				{
					uint num6 = array[(int)((UIntPtr)num5)];
					num2 = (array2[(int)((UIntPtr)num)] + array[(int)((UIntPtr)num5)] + num2 & 255U);
					array[(int)((UIntPtr)num5)] = array[(int)((UIntPtr)num2)];
					array[(int)((UIntPtr)num2)] = num6;
					num = (num + 1U) % 6U;
				}
				StringBuilder stringBuilder = new StringBuilder(cypherstr.Substring(6));
				num5 = 0U;
				while ((ulong)num5 < (ulong)((long)stringBuilder.Length))
				{
					num3 = (num3 + 1U & 255U);
					num = array[(int)((UIntPtr)num3)];
					num4 = (num + num4 & 255U);
					num2 = array[(int)((UIntPtr)num4)];
					array[(int)((UIntPtr)num3)] = num2;
					array[(int)((UIntPtr)num4)] = num;
					num = (num + num2 & 255U);
					uint num6 = (uint)stringBuilder[(int)num5];
					if (num6 < 44032U)
					{
						stringBuilder[(int)num5] = (char)(num6 - array[(int)((UIntPtr)num)]);
					}
					else
					{
						stringBuilder[(int)num5] = (char)(num6 ^ array[(int)((UIntPtr)num)]);
					}
					num5 += 1U;
				}
				for (num5 = 0U; num5 < 256U; num5 += 1U)
				{
					array[(int)((UIntPtr)num5)] = 0U;
				}
				s = stringBuilder.ToString();
				\u001A\u0004\u0002.\u0082\u0006\u0002(s, out num, out num2);
				return num == array2[0] + (array2[1] << 8) && num2 == array2[2] + (array2[3] << 8) + (array2[4] << 16) + (array2[5] << 24);
			}
			s = string.Empty;
			return cypherstr == null || cypherstr.Length == 0;
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00036B58 File Offset: 0x00033358
		private static void \u0082\u0006\u0002(string s, out uint crc16, out uint crc32)
		{
			uint num = 65535U;
			uint num2 = uint.MaxValue;
			if (s != null)
			{
				for (int i = 0; i < s.Length; i++)
				{
					num = (num >> 8 ^ \u001A\u0004\u0002.\u0016[(int)((UIntPtr)(((uint)s[i] ^ num) & 255U))]);
					num = (num >> 8 ^ \u001A\u0004\u0002.\u0016[(int)((UIntPtr)(((uint)(s[i] >> 8) ^ num) & 255U))]);
					num2 = (num2 >> 8 ^ \u001A\u0004\u0002.\u0017[(int)((UIntPtr)(((uint)s[i] ^ num2) & 255U))]);
					num2 = (num2 >> 8 ^ \u001A\u0004\u0002.\u0017[(int)((UIntPtr)(((uint)(s[i] >> 8) ^ num2) & 255U))]);
				}
			}
			crc16 = (~num & 65535U);
			crc32 = ~num2;
		}

		// Token: 0x0400063A RID: 1594
		private const string \u0001 = "Invalid Serial Number.";

		// Token: 0x0400063B RID: 1595
		private const string \u0002 = "Invalid Runtime Key.";

		// Token: 0x0400063C RID: 1596
		private const string \u0003 = "Licenses";

		// Token: 0x0400063D RID: 1597
		private const string \u0004 = "Software\\Wow6432Node\\Classes\\Licenses";

		// Token: 0x0400063E RID: 1598
		private string \u0005 = "SE";

		// Token: 0x0400063F RID: 1599
		private int \u0006 = 1;

		// Token: 0x04000640 RID: 1600
		private int \u0007 = 9;

		// Token: 0x04000641 RID: 1601
		private string \u0008 = "00";

		// Token: 0x04000642 RID: 1602
		private string \u000E = "000";

		// Token: 0x04000643 RID: 1603
		private string \u000F = string.Empty;

		// Token: 0x04000644 RID: 1604
		private string \u0010 = string.Empty;

		// Token: 0x04000645 RID: 1605
		private int \u0011;

		// Token: 0x04000646 RID: 1606
		private Guid \u0012;

		// Token: 0x04000647 RID: 1607
		private bool \u0013;

		// Token: 0x04000648 RID: 1608
		private string \u0014;

		// Token: 0x04000649 RID: 1609
		private static byte[] \u0015;

		// Token: 0x0400064A RID: 1610
		private static uint[] \u0016 = new uint[]
		{
			0U,
			49345U,
			49537U,
			320U,
			49921U,
			960U,
			640U,
			49729U,
			50689U,
			1728U,
			1920U,
			51009U,
			1280U,
			50625U,
			50305U,
			1088U,
			52225U,
			3264U,
			3456U,
			52545U,
			3840U,
			53185U,
			52865U,
			3648U,
			2560U,
			51905U,
			52097U,
			2880U,
			51457U,
			2496U,
			2176U,
			51265U,
			55297U,
			6336U,
			6528U,
			55617U,
			6912U,
			56257U,
			55937U,
			6720U,
			7680U,
			57025U,
			57217U,
			8000U,
			56577U,
			7616U,
			7296U,
			56385U,
			5120U,
			54465U,
			54657U,
			5440U,
			55041U,
			6080U,
			5760U,
			54849U,
			53761U,
			4800U,
			4992U,
			54081U,
			4352U,
			53697U,
			53377U,
			4160U,
			61441U,
			12480U,
			12672U,
			61761U,
			13056U,
			62401U,
			62081U,
			12864U,
			13824U,
			63169U,
			63361U,
			14144U,
			62721U,
			13760U,
			13440U,
			62529U,
			15360U,
			64705U,
			64897U,
			15680U,
			65281U,
			16320U,
			16000U,
			65089U,
			64001U,
			15040U,
			15232U,
			64321U,
			14592U,
			63937U,
			63617U,
			14400U,
			10240U,
			59585U,
			59777U,
			10560U,
			60161U,
			11200U,
			10880U,
			59969U,
			60929U,
			11968U,
			12160U,
			61249U,
			11520U,
			60865U,
			60545U,
			11328U,
			58369U,
			9408U,
			9600U,
			58689U,
			9984U,
			59329U,
			59009U,
			9792U,
			8704U,
			58049U,
			58241U,
			9024U,
			57601U,
			8640U,
			8320U,
			57409U,
			40961U,
			24768U,
			24960U,
			41281U,
			25344U,
			41921U,
			41601U,
			25152U,
			26112U,
			42689U,
			42881U,
			26432U,
			42241U,
			26048U,
			25728U,
			42049U,
			27648U,
			44225U,
			44417U,
			27968U,
			44801U,
			28608U,
			28288U,
			44609U,
			43521U,
			27328U,
			27520U,
			43841U,
			26880U,
			43457U,
			43137U,
			26688U,
			30720U,
			47297U,
			47489U,
			31040U,
			47873U,
			31680U,
			31360U,
			47681U,
			48641U,
			32448U,
			32640U,
			48961U,
			32000U,
			48577U,
			48257U,
			31808U,
			46081U,
			29888U,
			30080U,
			46401U,
			30464U,
			47041U,
			46721U,
			30272U,
			29184U,
			45761U,
			45953U,
			29504U,
			45313U,
			29120U,
			28800U,
			45121U,
			20480U,
			37057U,
			37249U,
			20800U,
			37633U,
			21440U,
			21120U,
			37441U,
			38401U,
			22208U,
			22400U,
			38721U,
			21760U,
			38337U,
			38017U,
			21568U,
			39937U,
			23744U,
			23936U,
			40257U,
			24320U,
			40897U,
			40577U,
			24128U,
			23040U,
			39617U,
			39809U,
			23360U,
			39169U,
			22976U,
			22656U,
			38977U,
			34817U,
			18624U,
			18816U,
			35137U,
			19200U,
			35777U,
			35457U,
			19008U,
			19968U,
			36545U,
			36737U,
			20288U,
			36097U,
			19904U,
			19584U,
			35905U,
			17408U,
			33985U,
			34177U,
			17728U,
			34561U,
			18368U,
			18048U,
			34369U,
			33281U,
			17088U,
			17280U,
			33601U,
			16640U,
			33217U,
			32897U,
			16448U
		};

		// Token: 0x0400064B RID: 1611
		private static uint[] \u0017 = new uint[]
		{
			0U,
			1996959894U,
			3993919788U,
			2567524794U,
			124634137U,
			1886057615U,
			3915621685U,
			2657392035U,
			249268274U,
			2044508324U,
			3772115230U,
			2547177864U,
			162941995U,
			2125561021U,
			3887607047U,
			2428444049U,
			498536548U,
			1789927666U,
			4089016648U,
			2227061214U,
			450548861U,
			1843258603U,
			4107580753U,
			2211677639U,
			325883990U,
			1684777152U,
			4251122042U,
			2321926636U,
			335633487U,
			1661365465U,
			4195302755U,
			2366115317U,
			997073096U,
			1281953886U,
			3579855332U,
			2724688242U,
			1006888145U,
			1258607687U,
			3524101629U,
			2768942443U,
			901097722U,
			1119000684U,
			3686517206U,
			2898065728U,
			853044451U,
			1172266101U,
			3705015759U,
			2882616665U,
			651767980U,
			1373503546U,
			3369554304U,
			3218104598U,
			565507253U,
			1454621731U,
			3485111705U,
			3099436303U,
			671266974U,
			1594198024U,
			3322730930U,
			2970347812U,
			795835527U,
			1483230225U,
			3244367275U,
			3060149565U,
			1994146192U,
			31158534U,
			2563907772U,
			4023717930U,
			1907459465U,
			112637215U,
			2680153253U,
			3904427059U,
			2013776290U,
			251722036U,
			2517215374U,
			3775830040U,
			2137656763U,
			141376813U,
			2439277719U,
			3865271297U,
			1802195444U,
			476864866U,
			2238001368U,
			4066508878U,
			1812370925U,
			453092731U,
			2181625025U,
			4111451223U,
			1706088902U,
			314042704U,
			2344532202U,
			4240017532U,
			1658658271U,
			366619977U,
			2362670323U,
			4224994405U,
			1303535960U,
			984961486U,
			2747007092U,
			3569037538U,
			1256170817U,
			1037604311U,
			2765210733U,
			3554079995U,
			1131014506U,
			879679996U,
			2909243462U,
			3663771856U,
			1141124467U,
			855842277U,
			2852801631U,
			3708648649U,
			1342533948U,
			654459306U,
			3188396048U,
			3373015174U,
			1466479909U,
			544179635U,
			3110523913U,
			3462522015U,
			1591671054U,
			702138776U,
			2966460450U,
			3352799412U,
			1504918807U,
			783551873U,
			3082640443U,
			3233442989U,
			3988292384U,
			2596254646U,
			62317068U,
			1957810842U,
			3939845945U,
			2647816111U,
			81470997U,
			1943803523U,
			3814918930U,
			2489596804U,
			225274430U,
			2053790376U,
			3826175755U,
			2466906013U,
			167816743U,
			2097651377U,
			4027552580U,
			2265490386U,
			503444072U,
			1762050814U,
			4150417245U,
			2154129355U,
			426522225U,
			1852507879U,
			4275313526U,
			2312317920U,
			282753626U,
			1742555852U,
			4189708143U,
			2394877945U,
			397917763U,
			1622183637U,
			3604390888U,
			2714866558U,
			953729732U,
			1340076626U,
			3518719985U,
			2797360999U,
			1068828381U,
			1219638859U,
			3624741850U,
			2936675148U,
			906185462U,
			1090812512U,
			3747672003U,
			2825379669U,
			829329135U,
			1181335161U,
			3412177804U,
			3160834842U,
			628085408U,
			1382605366U,
			3423369109U,
			3138078467U,
			570562233U,
			1426400815U,
			3317316542U,
			2998733608U,
			733239954U,
			1555261956U,
			3268935591U,
			3050360625U,
			752459403U,
			1541320221U,
			2607071920U,
			3965973030U,
			1969922972U,
			40735498U,
			2617837225U,
			3943577151U,
			1913087877U,
			83908371U,
			2512341634U,
			3803740692U,
			2075208622U,
			213261112U,
			2463272603U,
			3855990285U,
			2094854071U,
			198958881U,
			2262029012U,
			4057260610U,
			1759359992U,
			534414190U,
			2176718541U,
			4139329115U,
			1873836001U,
			414664567U,
			2282248934U,
			4279200368U,
			1711684554U,
			285281116U,
			2405801727U,
			4167216745U,
			1634467795U,
			376229701U,
			2685067896U,
			3608007406U,
			1308918612U,
			956543938U,
			2808555105U,
			3495958263U,
			1231636301U,
			1047427035U,
			2932959818U,
			3654703836U,
			1088359270U,
			936918000U,
			2847714899U,
			3736837829U,
			1202900863U,
			817233897U,
			3183342108U,
			3401237130U,
			1404277552U,
			615818150U,
			3134207493U,
			3453421203U,
			1423857449U,
			601450431U,
			3009837614U,
			3294710456U,
			1567103746U,
			711928724U,
			3020668471U,
			3272380065U,
			1510334235U,
			755167117U
		};
	}
}
