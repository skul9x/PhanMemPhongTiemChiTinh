using System;
using System.Collections;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using SubSonic.Utilities;

namespace SubSonic.Sugar
{
	/// <summary>
	/// Summary for the Web class
	/// </summary>
	// Token: 0x020000A4 RID: 164
	public static class Web
	{
		/// <summary>
		/// Whether or not the request originated from the local network, or more specifically from localhost or a NAT address.
		/// This property is only accurate if NAT addresses are a valid indicators of a request being from within the internal network.
		/// </summary>
		/// <value>
		/// 	<c>true</c> if this instance is local network request; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x0002A8C0 File Offset: 0x00028AC0
		public static bool IsLocalNetworkRequest
		{
			get
			{
				if (HttpContext.Current == null)
				{
					return false;
				}
				if (HttpContext.Current.Request.IsLocal)
				{
					return true;
				}
				string userHostAddress = HttpContext.Current.Request.UserHostAddress;
				string[] array = userHostAddress.Split(new char[]
				{
					'.'
				});
				int num = (int)Convert.ToInt16(array[0]);
				int num2 = (int)Convert.ToInt16(array[1]);
				return num == 10 || num == 127 || (num == 192 && num2 == 168) || (num == 172 && num2 > 15 && num2 < 33);
			}
		}

		/// <summary>
		/// Queries the string.
		/// </summary>
		/// <typeparam name="t"></typeparam>
		/// <param name="param">The param.</param>
		/// <returns></returns>
		// Token: 0x060008EC RID: 2284 RVA: 0x0002A95C File Offset: 0x00028B5C
		public static t QueryString<t>(string param)
		{
			t result = default(t);
			if (HttpContext.Current.Request.QueryString[param] != null)
			{
				object value = HttpContext.Current.Request[param];
				result = (t)((object)Utility.ChangeType(value, typeof(t)));
			}
			return result;
		}

		/// <summary>
		/// Cookies the specified param.
		/// </summary>
		/// <typeparam name="t"></typeparam>
		/// <param name="param">The param.</param>
		/// <returns></returns>
		// Token: 0x060008ED RID: 2285 RVA: 0x0002A9B0 File Offset: 0x00028BB0
		public static t Cookie<t>(string param)
		{
			t result = default(t);
			HttpCookie httpCookie = HttpContext.Current.Request.Cookies[param];
			if (httpCookie != null)
			{
				string value = httpCookie.Value;
				result = (t)((object)Utility.ChangeType(value, typeof(t)));
			}
			return result;
		}

		/// <summary>
		/// Sessions the value.
		/// </summary>
		/// <typeparam name="t"></typeparam>
		/// <param name="param">The param.</param>
		/// <returns></returns>
		// Token: 0x060008EE RID: 2286 RVA: 0x0002A9FC File Offset: 0x00028BFC
		public static t SessionValue<t>(string param)
		{
			t result = default(t);
			if (HttpContext.Current.Session[param] != null)
			{
				object value = HttpContext.Current.Session[param];
				result = (t)((object)Utility.ChangeType(value, typeof(t)));
			}
			return result;
		}

		/// <summary>
		/// Fetches a web page
		/// </summary>
		/// <param name="url">The URL.</param>
		/// <returns></returns>
		// Token: 0x060008EF RID: 2287 RVA: 0x0002AA4C File Offset: 0x00028C4C
		public static string ReadWebPage(string url)
		{
			WebRequest webRequest = WebRequest.Create(url);
			string result;
			using (Stream responseStream = webRequest.GetResponse().GetResponseStream())
			{
				StreamReader streamReader = new StreamReader(responseStream);
				result = streamReader.ReadToEnd();
				streamReader.Close();
			}
			return result;
		}

		/// <summary>
		/// Gets DNS information about a url and puts it in an array of strings
		/// </summary>
		/// <param name="url">either an ip address or a host name</param>
		/// <returns>
		/// a list with the host name, all the aliases, and all the addresses.
		/// </returns>
		// Token: 0x060008F0 RID: 2288 RVA: 0x0002AAA0 File Offset: 0x00028CA0
		public static string[] DNSLookup(string url)
		{
			ArrayList arrayList = new ArrayList();
			IPHostEntry hostEntry = Dns.GetHostEntry(url);
			arrayList.Add("HostName," + hostEntry.HostName);
			foreach (string str in hostEntry.Aliases)
			{
				arrayList.Add("Aliases," + str);
			}
			foreach (IPAddress arg in hostEntry.AddressList)
			{
				arrayList.Add("Address," + arg);
			}
			return (string[])arrayList.ToArray(typeof(string));
		}

		/// <summary>
		/// Return the images links in a given URL as an array of strings.
		/// </summary>
		/// <param name="url">The URL.</param>
		/// <param name="returnWithTag">if set to <c>true</c> the string are returned as an XHTML compliant img tag; otherwise returns a list of img URLs only</param>
		/// <returns>string array of all images on a page</returns>
		// Token: 0x060008F1 RID: 2289 RVA: 0x0002AB50 File Offset: 0x00028D50
		public static string[] ScrapeImages(string url, bool returnWithTag)
		{
			string input = Web.ReadWebPage(url);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<img[^>]+");
			stringBuilder.Append("src\\s*=\\s*");
			stringBuilder.Append("(?:\"(?<src>[^\"]*)\"|'(?<src>[^']*)'|(?<src>[^\"'>\\s]+))");
			stringBuilder.Append("[^>]*>");
			Regex regex = new Regex(stringBuilder.ToString(), RegexOptions.IgnoreCase);
			Match match = regex.Match(input);
			ArrayList arrayList = new ArrayList();
			arrayList.Add("<BASE href=\"" + url + "\">" + url);
			while (match.Success)
			{
				string value = match.Groups["src"].Value;
				string value2 = returnWithTag ? ("<img src=\"" + value + "\" alt=\"\" />") : value;
				arrayList.Add(value2);
				match = match.NextMatch();
			}
			string[] array = new string[arrayList.Count];
			arrayList.CopyTo(array);
			return array;
		}

		/// <summary>
		/// Return the images links in a given URL as an array of XHTML-compliant img tags.
		/// </summary>
		/// <param name="url">The URL to extract the images from.</param>
		/// <returns></returns>
		// Token: 0x060008F2 RID: 2290 RVA: 0x0002AC34 File Offset: 0x00028E34
		public static string[] ScrapeImages(string url)
		{
			return Web.ScrapeImages(url, true);
		}

		/// <summary>
		/// Scrapes a web page and parses out all the links.
		/// </summary>
		/// <param name="url">The URL.</param>
		/// <param name="makeLinkable">if set to <c>true</c> [make linkable].</param>
		/// <returns></returns>
		// Token: 0x060008F3 RID: 2291 RVA: 0x0002AC40 File Offset: 0x00028E40
		public static string[] ScrapeLinks(string url, bool makeLinkable)
		{
			string input = Web.ReadWebPage(url);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<a[^>]+");
			stringBuilder.Append("href\\s*=\\s*");
			stringBuilder.Append("(?:\"(?<href>[^\"]*)\"|'(?<href>[^']*)'|(?<href>[^\"'>\\s]+))");
			stringBuilder.Append("[^>]*>.*?</a>");
			Regex regex = new Regex(stringBuilder.ToString(), RegexOptions.IgnoreCase);
			Match match = regex.Match(input);
			ArrayList arrayList = new ArrayList();
			arrayList.Add("<BASE href=\"" + url + "\">" + url);
			while (match.Success)
			{
				string value = match.Groups["href"].Value;
				string value2 = makeLinkable ? string.Concat(new string[]
				{
					"<a href=\"",
					value,
					"\" target=\"_blank\">",
					value,
					"</a>"
				}) : value;
				arrayList.Add(value2);
				match = match.NextMatch();
			}
			string[] array = new string[arrayList.Count];
			arrayList.CopyTo(array);
			return array;
		}

		/// <summary>
		/// Calls the Gravatar service to and returns an HTML <img></img> tag for use on your pages.
		/// </summary>
		/// <param name="email">The email of the user</param>
		/// <param name="size">The size of the Gravatar image - 60 is standard</param>
		/// <returns>HTML image tag</returns>
		// Token: 0x060008F4 RID: 2292 RVA: 0x0002AD4C File Offset: 0x00028F4C
		public static string GetGravatar(string email, int size)
		{
			MD5 md = new MD5CryptoServiceProvider();
			byte[] array = md.ComputeHash(Encoding.ASCII.GetBytes(email));
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < array.Length; i++)
			{
				stringBuilder.Append(array[i].ToString("x2"));
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("<img src=\"");
			stringBuilder2.Append("http://www.gravatar.com/avatar.php?");
			stringBuilder2.Append("gravatar_id=" + stringBuilder);
			stringBuilder2.Append("&amp;rating=G");
			stringBuilder2.Append("&amp;size=" + size);
			stringBuilder2.Append("&amp;default=");
			stringBuilder2.Append(HttpContext.Current.Server.UrlEncode("http://example.com/noavatar.gif"));
			stringBuilder2.Append("\" alt=\"\" />");
			return stringBuilder2.ToString();
		}

		/// <summary>
		/// Given a valid email address, returns a short javascript block that will emit a valid
		/// mailto: link that can't be picked up by address harvesters. Call this method where you
		/// would normally place the link in your html code.
		/// </summary>
		/// <param name="emailText">The email address to convert to spam-free format</param>
		/// <returns></returns>
		// Token: 0x060008F5 RID: 2293 RVA: 0x0002AE34 File Offset: 0x00029034
		public static string CreateSpamFreeEmailLink(string emailText)
		{
			if (!string.IsNullOrEmpty(emailText))
			{
				string[] array = emailText.Split(new char[]
				{
					'@'
				});
				if (array.Length == 2)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<script type='text/javascript'>");
					stringBuilder.Append("var m = '" + array[0] + "';");
					stringBuilder.Append("var a = '" + array[1] + "';");
					stringBuilder.Append("var l = '" + emailText + "';");
					stringBuilder.Append("document.write('<a href=\"mailto:' + m + '@' + a + '\">' + l + '</a>');");
					stringBuilder.Append("</script>");
					return stringBuilder.ToString();
				}
			}
			return string.Empty;
		}

		/// <summary>
		/// A simple utility to output Lorem Ipsum text to your page.
		/// </summary>
		/// <param name="count">int count, the number of either paragraphs, words, or characters you would like to display.</param>
		/// <param name="method">string method, 'p' for paragraphs or 'w' for words or 'c'c for characters</param>
		/// <returns>
		/// string with the resulting lorem ipsum text
		/// </returns>
		// Token: 0x060008F6 RID: 2294 RVA: 0x0002AEE8 File Offset: 0x000290E8
		public static string GenerateLoremIpsum(int count, string method)
		{
			Random random = new Random();
			if (method.ToLower() == "p" && count > 1000)
			{
				throw new ArgumentOutOfRangeException("count", "Sorry, lorem ipsum control only allows 1000 or less paragraphs.");
			}
			string text = Web.LoadTextFromManifest("loremIpsum.txt");
			if (text == null)
			{
				throw new Exception("Could not load loremipsum.txt");
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (string.IsNullOrEmpty(method) || method.ToLower() == "p" || (method.ToLower() != "p" && method.ToLower() != "c" && method.ToLower() != "w"))
			{
				char[] separator = new char[]
				{
					'|'
				};
				string[] array = text.Split(separator);
				ArrayList arrayList = new ArrayList();
				foreach (string value in array)
				{
					arrayList.Add(value);
				}
				int num = array.Length;
				if (count > num)
				{
					int num2 = count - num;
					for (int j = 0; j < num2; j++)
					{
						int num3 = random.Next(0, num - 1);
						arrayList.Add(array[num3]);
					}
				}
				for (int k = 0; k < count; k++)
				{
					stringBuilder.Append("<p>");
					stringBuilder.Append(arrayList[k]);
					stringBuilder.Append("</p>");
				}
			}
			if (method.ToLower() == "c")
			{
				int length = text.Length;
				if (count > length)
				{
					int num4 = count / length;
					for (int l = 0; l < num4; l++)
					{
						string str = text;
						text += " ";
						text += str;
					}
				}
				stringBuilder.Append(Utility.ShortenText(text, count));
			}
			if (method.ToLower() == "w")
			{
				string[] array3 = text.Split(new char[]
				{
					' '
				});
				ArrayList arrayList2 = new ArrayList();
				foreach (string value2 in array3)
				{
					arrayList2.Add(value2);
				}
				int num5 = array3.Length;
				if (count > num5)
				{
					int num6 = count - num5;
					for (int n = 0; n < num6; n++)
					{
						int num7 = random.Next(0, num5 - 1);
						arrayList2.Add(array3[num7]);
					}
				}
				for (int num8 = 0; num8 < count; num8++)
				{
					stringBuilder.Append(arrayList2[num8]);
					stringBuilder.Append(" ");
				}
			}
			return stringBuilder.ToString();
		}

		/// <summary>
		/// Loads the text from manifest.
		/// </summary>
		/// <param name="templateFileName">Name of the template file.</param>
		/// <returns></returns>
		// Token: 0x060008F7 RID: 2295 RVA: 0x0002B180 File Offset: 0x00029380
		private static string LoadTextFromManifest(string templateFileName)
		{
			string result = null;
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			using (Stream manifestResourceStream = executingAssembly.GetManifestResourceStream("SubSonic.Sugar." + templateFileName))
			{
				if (manifestResourceStream != null)
				{
					StreamReader streamReader = new StreamReader(manifestResourceStream);
					result = streamReader.ReadToEnd();
					streamReader.Close();
				}
			}
			return result;
		}
	}
}
