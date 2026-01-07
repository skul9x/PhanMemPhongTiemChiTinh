using System;
using NLog.Internal;

namespace NLog
{
	/// <summary>
	/// Defines available log levels.
	/// </summary>
	// Token: 0x020000E4 RID: 228
	public sealed class LogLevel : IComparable
	{
		// Token: 0x060006CC RID: 1740 RVA: 0x00013432 File Offset: 0x00011632
		private LogLevel(string name, int ordinal)
		{
			this.name = name;
			this.ordinal = ordinal;
		}

		/// <summary>
		/// Gets the name of the log level.
		/// </summary>
		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x00013448 File Offset: 0x00011648
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x00013450 File Offset: 0x00011650
		internal static LogLevel MaxLevel
		{
			get
			{
				return LogLevel.Fatal;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x00013457 File Offset: 0x00011657
		internal static LogLevel MinLevel
		{
			get
			{
				return LogLevel.Trace;
			}
		}

		/// <summary>
		/// Gets the ordinal of the log level.
		/// </summary>
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x0001345E File Offset: 0x0001165E
		internal int Ordinal
		{
			get
			{
				return this.ordinal;
			}
		}

		/// <summary>
		/// Compares two <see cref="T:NLog.LogLevel" /> objects 
		/// and returns a value indicating whether 
		/// the first one is equal to the second one.
		/// </summary>
		/// <param name="level1">The first level.</param>
		/// <param name="level2">The second level.</param>
		/// <returns>The value of <c>level1.Ordinal == level2.Ordinal</c>.</returns>
		// Token: 0x060006D1 RID: 1745 RVA: 0x00013466 File Offset: 0x00011666
		public static bool operator ==(LogLevel level1, LogLevel level2)
		{
			if (object.ReferenceEquals(level1, null))
			{
				return object.ReferenceEquals(level2, null);
			}
			return !object.ReferenceEquals(level2, null) && level1.Ordinal == level2.Ordinal;
		}

		/// <summary>
		/// Compares two <see cref="T:NLog.LogLevel" /> objects 
		/// and returns a value indicating whether 
		/// the first one is not equal to the second one.
		/// </summary>
		/// <param name="level1">The first level.</param>
		/// <param name="level2">The second level.</param>
		/// <returns>The value of <c>level1.Ordinal != level2.Ordinal</c>.</returns>
		// Token: 0x060006D2 RID: 1746 RVA: 0x00013492 File Offset: 0x00011692
		public static bool operator !=(LogLevel level1, LogLevel level2)
		{
			if (object.ReferenceEquals(level1, null))
			{
				return !object.ReferenceEquals(level2, null);
			}
			return object.ReferenceEquals(level2, null) || level1.Ordinal != level2.Ordinal;
		}

		/// <summary>
		/// Compares two <see cref="T:NLog.LogLevel" /> objects 
		/// and returns a value indicating whether 
		/// the first one is greater than the second one.
		/// </summary>
		/// <param name="level1">The first level.</param>
		/// <param name="level2">The second level.</param>
		/// <returns>The value of <c>level1.Ordinal &gt; level2.Ordinal</c>.</returns>
		// Token: 0x060006D3 RID: 1747 RVA: 0x000134C4 File Offset: 0x000116C4
		public static bool operator >(LogLevel level1, LogLevel level2)
		{
			ParameterUtils.AssertNotNull(level1, "level1");
			ParameterUtils.AssertNotNull(level2, "level2");
			return level1.Ordinal > level2.Ordinal;
		}

		/// <summary>
		/// Compares two <see cref="T:NLog.LogLevel" /> objects 
		/// and returns a value indicating whether 
		/// the first one is greater than or equal to the second one.
		/// </summary>
		/// <param name="level1">The first level.</param>
		/// <param name="level2">The second level.</param>
		/// <returns>The value of <c>level1.Ordinal &gt;= level2.Ordinal</c>.</returns>
		// Token: 0x060006D4 RID: 1748 RVA: 0x000134EA File Offset: 0x000116EA
		public static bool operator >=(LogLevel level1, LogLevel level2)
		{
			ParameterUtils.AssertNotNull(level1, "level1");
			ParameterUtils.AssertNotNull(level2, "level2");
			return level1.Ordinal >= level2.Ordinal;
		}

		/// <summary>
		/// Compares two <see cref="T:NLog.LogLevel" /> objects 
		/// and returns a value indicating whether 
		/// the first one is less than the second one.
		/// </summary>
		/// <param name="level1">The first level.</param>
		/// <param name="level2">The second level.</param>
		/// <returns>The value of <c>level1.Ordinal &lt; level2.Ordinal</c>.</returns>
		// Token: 0x060006D5 RID: 1749 RVA: 0x00013513 File Offset: 0x00011713
		public static bool operator <(LogLevel level1, LogLevel level2)
		{
			ParameterUtils.AssertNotNull(level1, "level1");
			ParameterUtils.AssertNotNull(level2, "level2");
			return level1.Ordinal < level2.Ordinal;
		}

		/// <summary>
		/// Compares two <see cref="T:NLog.LogLevel" /> objects 
		/// and returns a value indicating whether 
		/// the first one is less than or equal to the second one.
		/// </summary>
		/// <param name="level1">The first level.</param>
		/// <param name="level2">The second level.</param>
		/// <returns>The value of <c>level1.Ordinal &lt;= level2.Ordinal</c>.</returns>
		// Token: 0x060006D6 RID: 1750 RVA: 0x00013539 File Offset: 0x00011739
		public static bool operator <=(LogLevel level1, LogLevel level2)
		{
			ParameterUtils.AssertNotNull(level1, "level1");
			ParameterUtils.AssertNotNull(level2, "level2");
			return level1.Ordinal <= level2.Ordinal;
		}

		/// <summary>
		/// Gets the <see cref="T:NLog.LogLevel" /> that corresponds to the specified ordinal.
		/// </summary>
		/// <param name="ordinal">The ordinal.</param>
		/// <returns>The <see cref="T:NLog.LogLevel" /> instance. For 0 it returns <see cref="F:NLog.LogLevel.Debug" />, 1 gives <see cref="F:NLog.LogLevel.Info" /> and so on.</returns>
		// Token: 0x060006D7 RID: 1751 RVA: 0x00013564 File Offset: 0x00011764
		public static LogLevel FromOrdinal(int ordinal)
		{
			switch (ordinal)
			{
			case 0:
				return LogLevel.Trace;
			case 1:
				return LogLevel.Debug;
			case 2:
				return LogLevel.Info;
			case 3:
				return LogLevel.Warn;
			case 4:
				return LogLevel.Error;
			case 5:
				return LogLevel.Fatal;
			case 6:
				return LogLevel.Off;
			default:
				throw new ArgumentException("Invalid ordinal.");
			}
		}

		/// <summary>
		/// Returns the <see cref="T:NLog.LogLevel" /> that corresponds to the supplied <see langword="string" />.
		/// </summary>
		/// <param name="levelName">The texual representation of the log level.</param>
		/// <returns>The enumeration value.</returns>
		// Token: 0x060006D8 RID: 1752 RVA: 0x000135CC File Offset: 0x000117CC
		public static LogLevel FromString(string levelName)
		{
			if (levelName == null)
			{
				throw new ArgumentNullException("levelName");
			}
			if (levelName.Equals("Trace", StringComparison.OrdinalIgnoreCase))
			{
				return LogLevel.Trace;
			}
			if (levelName.Equals("Debug", StringComparison.OrdinalIgnoreCase))
			{
				return LogLevel.Debug;
			}
			if (levelName.Equals("Info", StringComparison.OrdinalIgnoreCase))
			{
				return LogLevel.Info;
			}
			if (levelName.Equals("Warn", StringComparison.OrdinalIgnoreCase))
			{
				return LogLevel.Warn;
			}
			if (levelName.Equals("Error", StringComparison.OrdinalIgnoreCase))
			{
				return LogLevel.Error;
			}
			if (levelName.Equals("Fatal", StringComparison.OrdinalIgnoreCase))
			{
				return LogLevel.Fatal;
			}
			if (levelName.Equals("Off", StringComparison.OrdinalIgnoreCase))
			{
				return LogLevel.Off;
			}
			throw new ArgumentException("Unknown log level: " + levelName);
		}

		/// <summary>
		/// Returns a string representation of the log level.
		/// </summary>
		/// <returns>Log level name.</returns>
		// Token: 0x060006D9 RID: 1753 RVA: 0x00013683 File Offset: 0x00011883
		public override string ToString()
		{
			return this.Name;
		}

		/// <summary>
		/// Returns a hash code for this instance.
		/// </summary>
		/// <returns>
		/// A hash code for this instance, suitable for use in hashing algorithms and data structures like a hash table. 
		/// </returns>
		// Token: 0x060006DA RID: 1754 RVA: 0x0001368B File Offset: 0x0001188B
		public override int GetHashCode()
		{
			return this.Ordinal;
		}

		/// <summary>
		/// Determines whether the specified <see cref="T:System.Object" /> is equal to this instance.
		/// </summary>
		/// <param name="obj">The <see cref="T:System.Object" /> to compare with this instance.</param>
		/// <returns>
		/// Value of <c>true</c> if the specified <see cref="T:System.Object" /> is equal to this instance; otherwise, <c>false</c>.
		/// </returns>
		/// <exception cref="T:System.NullReferenceException">
		/// The <paramref name="obj" /> parameter is null.
		/// </exception>
		// Token: 0x060006DB RID: 1755 RVA: 0x00013694 File Offset: 0x00011894
		public override bool Equals(object obj)
		{
			LogLevel logLevel = obj as LogLevel;
			return logLevel != null && this.Ordinal == logLevel.Ordinal;
		}

		/// <summary>
		/// Compares the level to the other <see cref="T:NLog.LogLevel" /> object.
		/// </summary>
		/// <param name="obj">
		/// The object object.
		/// </param>
		/// <returns>
		/// A value less than zero when this logger's <see cref="P:NLog.LogLevel.Ordinal" /> is 
		/// less than the other logger's ordinal, 0 when they are equal and 
		/// greater than zero when this ordinal is greater than the
		/// other ordinal.
		/// </returns>
		// Token: 0x060006DC RID: 1756 RVA: 0x000136BC File Offset: 0x000118BC
		public int CompareTo(object obj)
		{
			LogLevel logLevel = (LogLevel)obj;
			return this.Ordinal - logLevel.Ordinal;
		}

		/// <summary>
		/// Trace log level.
		/// </summary>
		// Token: 0x04000202 RID: 514
		public static readonly LogLevel Trace = new LogLevel("Trace", 0);

		/// <summary>
		/// Debug log level.
		/// </summary>
		// Token: 0x04000203 RID: 515
		public static readonly LogLevel Debug = new LogLevel("Debug", 1);

		/// <summary>
		/// Info log level.
		/// </summary>
		// Token: 0x04000204 RID: 516
		public static readonly LogLevel Info = new LogLevel("Info", 2);

		/// <summary>
		/// Warn log level.
		/// </summary>
		// Token: 0x04000205 RID: 517
		public static readonly LogLevel Warn = new LogLevel("Warn", 3);

		/// <summary>
		/// Error log level.
		/// </summary>
		// Token: 0x04000206 RID: 518
		public static readonly LogLevel Error = new LogLevel("Error", 4);

		/// <summary>
		/// Fatal log level.
		/// </summary>
		// Token: 0x04000207 RID: 519
		public static readonly LogLevel Fatal = new LogLevel("Fatal", 5);

		/// <summary>
		/// Off log level.
		/// </summary>
		// Token: 0x04000208 RID: 520
		public static readonly LogLevel Off = new LogLevel("Off", 6);

		// Token: 0x04000209 RID: 521
		private readonly int ordinal;

		// Token: 0x0400020A RID: 522
		private readonly string name;
	}
}
