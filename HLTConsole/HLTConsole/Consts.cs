using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HLTStudio
{
	public static class Consts
	{
		/// <summary>
		/// ログ出力先
		/// </summary>
		public const string LOG_DIR = @"C:\home\CodexBatchCLO_Log";

		/// <summary>
		/// ログファイル名
		/// </summary>
		public const string LOG_FILE_NAME = "CodexBatchCLO.log";

		/// <summary>
		/// ログファイルの最大サイズ(単位：バイト)
		/// </summary>
		public const long LOG_FILE_SIZE_MAX = 3_000_000L;

		/// <summary>
		/// Codex実行時の作業ルート
		/// </summary>
		public const string CODEX_DEFAULT_WORKING_DIR = @"C:\temp";
	}
}
