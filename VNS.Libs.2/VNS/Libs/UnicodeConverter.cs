using System;
using System.Collections.Generic;
using System.Data;

namespace VNS.Libs
{
	// Token: 0x02000070 RID: 112
	public class UnicodeConverter
	{
		// Token: 0x06000603 RID: 1539 RVA: 0x00020890 File Offset: 0x0001EA90
		public string TCVN3ToUnicode(string value)
		{
			string result;
			try
			{
				char[] array = Utility.UpperCaseFirstLetter(value).ToCharArray();
				for (int i = 0; i < array.Length; i++)
				{
					if (this.tcvnchars.Contains(array[i]))
					{
						array[i] = this.unichars[this.tcvnchars.IndexOf(array[i])];
					}
				}
				result = new string(array);
			}
			catch
			{
				result = value;
			}
			return result;
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00020910 File Offset: 0x0001EB10
		public string Unicode2TCVN3(string value)
		{
			string result;
			try
			{
				char[] array = Utility.UpperCaseFirstLetter(value).ToCharArray();
				for (int i = 0; i < array.Length; i++)
				{
					if (this.unichars.Contains(array[i]))
					{
						array[i] = this.tcvnchars[this.unichars.IndexOf(array[i])];
					}
				}
				result = new string(array);
			}
			catch
			{
				result = value;
			}
			return result;
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00020990 File Offset: 0x0001EB90
		public void ConvertData(ref DataTable dtData, bool IsUnicode2TCVN3)
		{
			try
			{
				foreach (object obj in dtData.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					if (dataColumn.DataType.Equals(typeof(string)))
					{
						foreach (object obj2 in dtData.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							dataRow[dataColumn.ColumnName] = (IsUnicode2TCVN3 ? this.Unicode2TCVN3(dataRow[dataColumn.ColumnName].ToString()) : this.TCVN3ToUnicode(dataRow[dataColumn.ColumnName].ToString()));
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00020AC8 File Offset: 0x0001ECC8
		public void ConvertData(ref DataTable dtData, List<string> lstColumnWillbeConverted, bool IsUnicode2TCVN3)
		{
			try
			{
				foreach (object obj in dtData.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					if (lstColumnWillbeConverted.Contains(dataColumn.ColumnName) && dataColumn.DataType.Equals(typeof(string)))
					{
						foreach (object obj2 in dtData.Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							dataRow[dataColumn.ColumnName] = (IsUnicode2TCVN3 ? this.Unicode2TCVN3(dataRow[dataColumn.ColumnName].ToString()) : this.TCVN3ToUnicode(dataRow[dataColumn.ColumnName].ToString()));
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x04000302 RID: 770
		private List<char> tcvnchars = new List<char>
		{
			'µ',
			'¸',
			'¶',
			'·',
			'¹',
			'µ',
			'¸',
			'¶',
			'·',
			'¹',
			'¨',
			'»',
			'¾',
			'¼',
			'½',
			'Æ',
			'¡',
			'»',
			'¾',
			'¼',
			'½',
			'Æ',
			'©',
			'Ç',
			'Ê',
			'È',
			'É',
			'Ë',
			'¢',
			'Ç',
			'Ê',
			'È',
			'É',
			'Ë',
			'®',
			'Ì',
			'Ð',
			'Î',
			'Ï',
			'Ñ',
			'§',
			'Ì',
			'Ð',
			'Î',
			'Ï',
			'Ñ',
			'ª',
			'Ò',
			'Õ',
			'Ó',
			'Ô',
			'Ö',
			'£',
			'Ò',
			'Õ',
			'Ó',
			'Ö',
			'×',
			'Ý',
			'Ø',
			'Ü',
			'Þ',
			'×',
			'Ý',
			'Ø',
			'Ü',
			'Þ',
			'ß',
			'ã',
			'á',
			'â',
			'ä',
			'ß',
			'ã',
			'á',
			'â',
			'ä',
			'«',
			'å',
			'è',
			'æ',
			'ç',
			'é',
			'¤',
			'å',
			'è',
			'æ',
			'ç',
			'é',
			'¬',
			'ê',
			'í',
			'ë',
			'ì',
			'î',
			'¥',
			'ê',
			'í',
			'ë',
			'ì',
			'î',
			'ï',
			'ó',
			'ñ',
			'ò',
			'ô',
			'ï',
			'ó',
			'ñ',
			'ò',
			'ô',
			'­',
			'õ',
			'ø',
			'ö',
			'÷',
			'ù',
			'¦',
			'õ',
			'ø',
			'ö',
			'÷',
			'ù',
			'ú',
			'ý',
			'û',
			'ü',
			'þ',
			'ú',
			'ý',
			'û',
			'ü',
			'þ'
		};

		// Token: 0x04000303 RID: 771
		private List<char> unichars = new List<char>
		{
			'à',
			'á',
			'ả',
			'ã',
			'ạ',
			'À',
			'Á',
			'Ả',
			'Ã',
			'Ạ',
			'ă',
			'ằ',
			'ắ',
			'ẳ',
			'ẵ',
			'ặ',
			'Ă',
			'Ằ',
			'Ắ',
			'Ẳ',
			'Ẵ',
			'Ặ',
			'â',
			'ầ',
			'ấ',
			'ẩ',
			'ẫ',
			'ậ',
			'Â',
			'Ầ',
			'Ấ',
			'Ẩ',
			'Ẫ',
			'Ậ',
			'đ',
			'è',
			'é',
			'ẻ',
			'ẽ',
			'ẹ',
			'Đ',
			'È',
			'É',
			'Ẻ',
			'Ẽ',
			'Ẹ',
			'ê',
			'ề',
			'ế',
			'ể',
			'ễ',
			'ệ',
			'Ê',
			'Ề',
			'Ế',
			'Ể',
			'Ệ',
			'ì',
			'í',
			'ỉ',
			'ĩ',
			'ị',
			'Ì',
			'Í',
			'Ỉ',
			'Ĩ',
			'Ị',
			'ò',
			'ó',
			'ỏ',
			'õ',
			'ọ',
			'Ò',
			'Ó',
			'Ỏ',
			'Õ',
			'Ọ',
			'ô',
			'ồ',
			'ố',
			'ổ',
			'ỗ',
			'ộ',
			'Ô',
			'Ồ',
			'Ố',
			'Ổ',
			'Ỗ',
			'Ộ',
			'ơ',
			'ờ',
			'ớ',
			'ở',
			'ỡ',
			'ợ',
			'Ơ',
			'Ờ',
			'Ớ',
			'Ở',
			'Ỡ',
			'Ợ',
			'ù',
			'ú',
			'ủ',
			'ũ',
			'ụ',
			'Ù',
			'Ú',
			'Ủ',
			'Ũ',
			'Ụ',
			'ư',
			'ừ',
			'ứ',
			'ử',
			'ữ',
			'ự',
			'Ư',
			'Ừ',
			'Ứ',
			'Ử',
			'Ữ',
			'Ự',
			'ỳ',
			'ý',
			'ỷ',
			'ỹ',
			'ỵ',
			'Ỳ',
			'Ý',
			'Ỷ',
			'Ỹ',
			'Ỵ'
		};

		// Token: 0x04000304 RID: 772
		private char[] convertTable;

		// Token: 0x04000305 RID: 773
		private char[] convertTableUNICODE2TCVN3;
	}
}
