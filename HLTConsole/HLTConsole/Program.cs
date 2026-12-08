using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using HLTStudio.Commons;
using HLTStudio.Modules;
using HLTStudio.Tests;

namespace HLTStudio
{
	class Program
	{
		static void Main(string[] args)
		{
			ProcMain.CUIMain(new Program().Main2);
		}

		private void Main2(ArgsReader ar)
		{
			if (ProcMain.DEBUG)
			{
				Main3();
			}
			else
			{
				Main4(ar);
			}
			SCommon.OpenOutputDirIfCreated();
		}

		private void Main3()
		{
#if DEBUG
			// -- choose one --

			//Main4(new ArgsReader(new string[] { }));
			//Main4(new ArgsReader(new string[] { }));
			//Main4(new ArgsReader(new string[] { }));
			//new Test0001().Test01();

			// --
#endif
			SCommon.Pause();
		}

		private void Main4(ArgsReader ar)
		{
			try
			{
				Main5(ar);
			}
			catch (Exception ex)
			{
				ProcMain.WriteLog(ex);

				// サーバーでバッチ的に呼び出されるため、入力待ちしてはならない！
				//
				//MessageBox.Show(ex.ToString(), $"{Path.GetFileNameWithoutExtension(ProcMain.SelfFile)} / エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void Main5(ArgsReader ar)
		{
			Logger.Initialize();

			try
			{
				ProcMain.WriteLog("CodexBatch-CLO.開始");

				const int ITERATION_MAX = 30;

				for (int iteration = 1; iteration <= ITERATION_MAX; iteration++)
				{
					ProcMain.WriteLog($"CodexBatch-CLO.繰り返し処理開始 ( {iteration} 回目 / 最大 {ITERATION_MAX} 回 )");

					{
						CodexService service = new CodexService();
						CodexService.残りトークンセット_t quotaWindows = service.Get残りトークンセット();

						EnsureSufficientQuota(quotaWindows);
					}

					{
						CodexService service = new CodexService();

						OperationServer.TryPerform(service);
					}

					ProcMain.WriteLog("CodexBatch-CLO.繰り返し処理終了");
				}

				ProcMain.WriteLog("CodexBatch-CLO.正常終了");
			}
			catch (Exception ex)
			{
				ProcMain.WriteLog("CodexBatch-CLO.中止またはエラー終了");
				ProcMain.WriteLog(ex);
			}
		}

		private void EnsureSufficientQuota(CodexService.残りトークンセット_t quotaWindows)
		{
			foreach (var quotaWindow in quotaWindows.Array)
			{
				ProcMain.WriteLog("残りトークン量：{");
				ProcMain.WriteLog($"nt.使用済みパーセント: {quotaWindow.使用済みパーセント:F3}");
				ProcMain.WriteLog($"nt.使用可能パーセント: {quotaWindow.使用可能パーセント:F3}");
				ProcMain.WriteLog($"nt.利用制限の時間枠_H: {quotaWindow.利用制限の時間枠_H:F3}");
				ProcMain.WriteLog($"nt.リセットまでの時間_H: {quotaWindow.リセットまでの時間_H:F3}");
				ProcMain.WriteLog($"nt.前回リセットからの経過時間_H: {quotaWindow.前回リセットからの経過時間_H:F3}");
				ProcMain.WriteLog($"nt.リセットまでの時間_パーセント: {quotaWindow.リセットまでの時間_パーセント:F3}");
				ProcMain.WriteLog("}");
			}

			foreach (var quotaWindow in quotaWindows.Array)
			{
				var a = quotaWindow.使用可能パーセント / 100.0;
				var b = quotaWindow.リセットまでの時間_パーセント / 100.0;

				ProcMain.WriteLog($"a: {a:F5}");
				ProcMain.WriteLog($"b: {b:F5}");

				a = SCommon.ToRange(a, 0.0, 1.0); // 2bs
				b = SCommon.ToRange(b, 0.0, 1.0); // 2bs

				if (quotaWindow.利用制限の時間枠_H < 12.0)
				{
					// 以下となるような右肩上がりの放物線
					// 0.0 -> 0.3
					// 0.2 -> 0.8
					// 1.0 -> 1.0
					//
					b = 1.0 - 0.7 * Math.Pow(1.0 - b, 5.61404);
				}
				else
				{
					const double KEEP_RATE = 0.3;

					b *= 1.0 - KEEP_RATE;
					b += KEEP_RATE;
				}

				ProcMain.WriteLog($"a: {a:F5} (Modified)");
				ProcMain.WriteLog($"b: {b:F5} (Modified)");

				if (a - b < -SCommon.EPSIRLON) // ? Clearly a < b
				{
					throw new Exception("残りトークン量が規定値を下回っているため、実行しません！");
				}
			}
		}
	}
}
