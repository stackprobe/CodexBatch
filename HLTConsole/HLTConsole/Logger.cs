using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HLTStudio.Commons;

namespace HLTStudio
{
	public static class Logger
	{
		private static string LOG_FILE_MAIN => Path.Combine(Consts.LOG_DIR, Consts.LOG_FILE_NAME);
		private static string LOG_FILE_BACKUP_001 => LOG_FILE_MAIN + "~001.log";
		private static string LOG_FILE_BACKUP_002 => LOG_FILE_MAIN + "~002.log";

		public static void Initialize()
		{
			if (!Directory.Exists(Consts.LOG_DIR))
				throw new Exception("no LOG_DIR");

			if (
				File.Exists(LOG_FILE_MAIN) &&
				new FileInfo(LOG_FILE_MAIN).Length > Consts.LOG_FILE_SIZE_MAX
				)
			{
				SCommon.DeletePath(LOG_FILE_BACKUP_002);

				if (File.Exists(LOG_FILE_BACKUP_001))
					SCommon.EnsureMoveFile(LOG_FILE_BACKUP_001, LOG_FILE_BACKUP_002);

				SCommon.EnsureMoveFile(LOG_FILE_MAIN, LOG_FILE_BACKUP_001);
			}

			ProcMain.WriteLog = message =>
			{
				try
				{
					string line = $"[{SimpleDateTime.Now}] {message}";

					Console.WriteLine(line);

					using (var writer = SCommon.OpenFile_m.OpenTextFileForAppend(LOG_FILE_MAIN, Encoding.UTF8))
					{
						writer.WriteLine(line);
					}
				}
				catch
				{ }
			};
		}
	}
}
