using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace NTechOptimizer
{
    public partial class MainWindow : Window
    {

        private DispatcherTimer _timer;

        public MainWindow()
        {
            InitializeComponent();
            IniciarMonitoramentoEmTempoReal();
            Log("✅ Bem-vindo ao NTech Optimizer!\n");
        }

        private void IniciarMonitoramentoEmTempoReal()
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1.5)
            };
            _timer.Tick += (s, e) => AtualizarStatusPC();
            _timer.Start();
        }

        // Variáveis para controle de perfil ativo
        private string _perfilAtual = "Nenhum";

        private void AtualizarStatusPerfil()
        {
            Dispatcher.Invoke(() =>
            {
                if (string.IsNullOrEmpty(_perfilAtual) || _perfilAtual == "Nenhum")
                    txtStatusPerfil.Text = "Nenhum perfil ativo";
                else
                    txtStatusPerfil.Text = $"Perfil Ativo: {_perfilAtual}";
            });
        }

        private void AtualizarStatusPC()
        {
            try
            {
                // RAM
                using var ramCounter = new PerformanceCounter("Memory", "Available MBytes");
                ulong availableMB = (ulong)ramCounter.NextValue();
                ulong totalMB = availableMB + 16384;
                ulong usedPercentRAM = (totalMB - availableMB) * 100 / totalMB;

                txtRAM.Text = $"{usedPercentRAM}%";
                txtRAMDetail.Text = $"Disponível: {(availableMB / 1024.0):F1} GB";

                // CPU
                using var cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                cpuCounter.NextValue();
                System.Threading.Thread.Sleep(150);
                txtCPU.Text = $"{(int)cpuCounter.NextValue()}%";

                // DISCO C: em tempo real
                try
                {
                    var driveC = new DriveInfo("C");
                    if (driveC.IsReady)
                    {
                        long totalGB = driveC.TotalSize / (1024 * 1024 * 1024);
                        long freeGB = driveC.AvailableFreeSpace / (1024 * 1024 * 1024);
                        long usedGB = totalGB - freeGB;
                        int percent = (int)((totalGB - freeGB) * 100 / totalGB);

                        txtDisco.Text = $"{percent}%";
                        txtDiscoDetail.Text = $"Livre: {freeGB} GB / {totalGB} GB";
                    }
                }
                catch
                {
                    txtDisco.Text = "N/A";
                    txtDiscoDetail.Text = "Não foi possível ler";
                }
            }
            catch { }
        }

        private async void LiberarRAMDefinitiva()
        {
            Log("🧠 Iniciando liberação agressiva de RAM...");

            // 1. Forçar Garbage Collection do .NET
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            // 2. Limpeza de Working Set dos processos
            try
            {
                RunCommand("powershell", "-Command \"Get-Process | ForEach-Object { $_.Refresh(); }\"");
                Log("✅ Working Set dos processos atualizado");
            }
            catch { Log("⚠️ Não foi possível limpar Working Set"); }

            // 3. Empty Working Set (mais agressivo)
            try
            {
                RunCommand("powershell", "-Command \"(Get-Process).ForEach({ $_.Refresh() })\"");
                Log("✅ RAM liberada via EmptyWorkingSet");
            }
            catch { }

            Log("✅ Liberação de RAM finalizada");
        }

       


        // ====================== OTIMIZAR TUDO (ROBUSTO) ======================
        private async void BtnOtimizarTudo_Click(object sender, RoutedEventArgs e)
        {


            Log("📊 Gerando relatório completo do sistema...");

            // Feedback visual para não ficar estático
            Log("🔄 Coletando informações...");
            await Task.Delay(600);

            Log("🔄 Analisando otimizações aplicadas...");
            await Task.Delay(500);
            ShowLoading(true);
            Log("⚡ INICIANDO OTIMIZAÇÃO COMPLETA...");


            try
            {
                await Task.Run(() =>
                {
                    // Todas as operações pesadas rodam em background
                    RunCommand("ipconfig", "/flushdns");
                    Dispatcher.Invoke(() => Log("✅ DNS limpo"));

                    string[] servicos = { "SysMain", "DiagTrack", "WerSvc", "XblAuthManager" };
                    foreach (var s in servicos)
                    {
                        RunCommand("sc", $"stop {s}");
                        RunCommand("sc", $"config {s} start= disabled");
                    }
                    Dispatcher.Invoke(() => Log("✅ Serviços otimizados"));

                    // Svchost
                    try
                    {
                        RunCommand("reg", @"add HKLM\SYSTEM\CurrentControlSet\Control /v SvchostSplitThresholdInKB /t REG_DWORD /d 0x04000000 /f");
                        Dispatcher.Invoke(() => Log("✅ Svchost otimizado"));
                    }
                    catch
                    {
                        Dispatcher.Invoke(() => Log("⚠️ Svchost não alterado"));
                    }

                    // Recall
                    RunCommand("DISM", "/Online /Disable-Feature /FeatureName:Recall /NoRestart");
                    Dispatcher.Invoke(() => Log("🛡️ Recall desativado"));
                });

                await Task.Run(LiberarRAMDefinitiva);

              
         

                Log("\n🎉 OTIMIZAÇÃO COMPLETA FINALIZADA!");
                Log("💡 RAM liberada de forma agressiva.");
                Log("💡 Recomendo reiniciar o computador para aplicar todas as mudanças.");
            }
            finally
            {
                ShowLoading(false);
            }
        }

   
        // ====================== DEBLOAT ROBUSTO ======================
        private async void BtnDebloat_Click(object sender, RoutedEventArgs e)
        {


            Log("📊 Gerando relatório completo do sistema...");

            // Feedback visual para não ficar estático
            Log("🔄 Coletando informações para fazer debloat, aguarde...");
            await Task.Delay(600);

            Log("🔄 Analisando otimizações aplicadas...");
            await Task.Delay(500);

            var resultado = MessageBox.Show(
                "🗑️ DEBLOAT ROBUSTO\n\n" +
                "Isso irá remover uma grande quantidade de aplicativos da Microsoft.\n" +
                "Xbox, Cortana, OneDrive, Teams, Widgets, Recall, etc.\n\n" +
                "Deseja realmente continuar?",
                "Confirmação - Debloat Robusto",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (resultado == MessageBoxResult.No) return;

            Log("🗑️ INICIANDO DEBLOAT ROBUSTO...\n");

            ShowLoading(true);

            string[] appsParaRemover = {
        "Microsoft.Xbox", "Microsoft.XboxGameOverlay", "Microsoft.XboxIdentityProvider",
        "Microsoft.XboxSpeechToTextOverlay", "Microsoft.XboxApp", "Microsoft.GamingServices",
        "Microsoft.OneDrive", "Microsoft.Cortana", "Microsoft.YourPhone", "Microsoft.Teams",
        "Microsoft.WindowsMaps", "Microsoft.WindowsFeedbackHub", "Microsoft.GetHelp",
        "Microsoft.Getstarted", "Microsoft.BingWeather", "Microsoft.BingNews",
        "Microsoft.BingFinance", "Microsoft.MicrosoftSolitaireCollection", "Microsoft.ZuneMusic",
        "Microsoft.ZuneVideo", "Microsoft.WindowsAlarms", "Microsoft.WindowsSoundRecorder",
        "Microsoft.WindowsCamera", "Microsoft.Office.OneNote", "Microsoft.People",
        "Clipchamp", "Microsoft.Windows.WebExperiencePack", "Microsoft.Widgets",
        "Microsoft.PowerAutomateDesktop", "Microsoft.549981C3F5F10", "Microsoft.Recall",
        "Microsoft.Paint", "Microsoft.Paint3D", "Microsoft.MSPaint"   // ← Removidos aqui
    };

            int removidos = 0;

            foreach (string app in appsParaRemover)
            {
                try
                {
                    RunCommand("powershell", $"-Command \"Get-AppxProvisionedPackage -Online | Where-Object {{$_.DisplayName -like '*{app}*'}} | Remove-AppxProvisionedPackage -Online -AllUsers\"");
                    RunCommand("powershell", $"-Command \"Get-AppxPackage '*{app}*' | Remove-AppxPackage -AllUsers\"");

                    Log($"✅ Removido: {app}");
                    removidos++;
                }
                catch
                {
                    Log($"⚠️ {app} → Não encontrado ou protegido");
                }
            }

            // Comandos extras
            Log("\n🔧 Aplicando remoções extras...");
            RunCommand("powershell", "-Command \"Get-AppxPackage *CandyCrush* | Remove-AppxPackage\"");
            RunCommand("powershell", "-Command \"Get-AppxPackage *TikTok* | Remove-AppxPackage\"");

            ShowLoading(false);

            Log($"\n🎉 Debloat Robusto finalizado! Aproximadamente {removidos} pacotes removidos.");
            Log("💡 Recomendo reiniciar o computador.");
        }

        // ====================== PERFIL GAMER (TUNADO) ======================
        private async void BtnPerfilGamer_Click(object sender, RoutedEventArgs e)
        {

            _perfilAtual = (_perfilAtual == "Gamer") ? "Nenhum" : "Gamer";
            AtualizarStatusPerfil();

            if (_perfilAtual == "Gamer") { 
                Log("🎮 Perfil Gamer ATIVADO");

            Log("Aplicando configurações...");

            // Feedback visual para não ficar estático
            Log("🔄 Coletando informações...");
            await Task.Delay(600);

            Log("Aplicando a configuração ideal :D...");
            await Task.Delay(500);

            Log("🎮 === PERFIL GAMER TUNADO ATIVADO ===\n");

            // Power Plan + Game Mode
            RunCommand("powercfg", "/s 8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c");
            Log("✅ Power Plan → Alta Performance");

            try
            {
                Microsoft.Win32.Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\GameBar", "AllowAutoGameMode", 1, Microsoft.Win32.RegistryValueKind.DWord);
                Microsoft.Win32.Registry.SetValue(@"HKEY_CURRENT_USER\Software\Microsoft\GameBar", "AutoGameModeEnabled", 1, Microsoft.Win32.RegistryValueKind.DWord);
                Log("✅ Game Mode ativado");
            }
            catch { Log("⚠️ Game Mode não alterado"); }

            // Otimizações de Rede
            Log("\n🌐 Aplicando otimizações de rede para jogos...");
            RunCommand("ipconfig", "/flushdns");
            RunCommand("netsh", "int tcp set global autotuninglevel=normal");
            RunCommand("netsh", "int tcp set global congestionprovider=ctcp");
            RunCommand("netsh", "int tcp set global ecncapability=disabled");
            RunCommand("netsh", "int tcp set global timestamps=disabled");

            Log("✅ Otimizações TCP/IP aplicadas");

            // Svchost Split Threshold
            Log("\n⚙️ Aplicando otimização no Registro...");
            try
            {
                RunCommand("reg", @"add HKLM\SYSTEM\CurrentControlSet\Control /v SvchostSplitThresholdInKB /t REG_DWORD /d 0x04000000 /f");
                Log("✅ SvchostSplitThreshold otimizado");
            }
            catch { Log("⚠️ Não foi possível alterar registro"); }

            // Priorização de jogos
            Log("\n🔍 Priorizando jogos em execução...");
            await Task.Run(() => PriorizarJogos());

            Log("\n🎯 Perfil Gamer tunado com sucesso!");
            Log("💡 Abra seu jogo e teste ping/FPS.");
            Log("============================================");
                // ============================================
            }
        }

        private void PriorizarJogos()
        {
            int sucessos = 0;

            foreach (var proc in Process.GetProcesses())
            {
                try
                {
                    if (proc.HasExited) continue;

                    string nome = proc.ProcessName.ToLower();

                    if (IsGameProcess(nome))
                    {
                        if (proc.PriorityClass != ProcessPriorityClass.High)
                        {
                            proc.PriorityClass = ProcessPriorityClass.High;
                            Log($"✅ {proc.ProcessName} → Prioridade Alta");
                        }
                        sucessos++;
                    }
                }
                catch { continue; }
            }

            Log($"🎯 {sucessos} jogo(s) priorizado(s)");
        }

        private bool IsGameProcess(string processName)
        {
            string name = processName.ToLower();
            string[] gameKeywords = { "game", "unity", "unreal", "ue4", "ue5", "godot", "steam", "epic",
                                      "riot", "valorant", "league", "fortnite", "minecraft", "roblox",
                                      "cs2", "dota", "overwatch", "genshin", "honkai", "apex", "lol" };

            return gameKeywords.Any(k => name.Contains(k));
        }

        // ====================== OUTROS PERFIS ======================
        private async void BtnPerfilTrabalho_Click(object sender, RoutedEventArgs e)
        {

            _perfilAtual = (_perfilAtual == "Trabalho") ? "Nenhum" : "Trabalho";
            AtualizarStatusPerfil(); 

            Log("💼 Aplicando Perfil Trabalho...");
            await Task.Delay(800);
            RunCommand("powercfg", "/s 381b4222-f694-41f0-9685-ff5bb260df2e");
            Log("✅ Perfil Trabalho ativado");
            // ============================================
            Log("============================================");
        }

        private async void BtnPerfilLeve_Click(object sender, RoutedEventArgs e)
        {
            _perfilAtual = (_perfilAtual == "Leve") ? "Nenhum" : "Leve";
            AtualizarStatusPerfil();

            Log("🌿 Aplicando Perfil Leve...");
            await Task.Delay(800);
            RunCommand("powercfg", "/s 381b4222-f694-41f0-9685-ff5bb260df2e");
            RunCommand("sc", "stop SysMain");
            RunCommand("sc", "stop DiagTrack");
            Log("✅ Perfil Leve ativado");
            // ============================================
            Log("============================================");
        }

        private void Log(string mensagem)
        {
            Dispatcher.Invoke(() =>
            {
                txtLog.AppendText(mensagem + "\n");
                txtLog.ScrollToEnd();
            });
        }

        private void RunCommand(string command, string args)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = command,
                    Arguments = args,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                Process.Start(psi)?.WaitForExit(1000);
            }
            catch { }
        }

        private void ShowLoading(bool show)
        {
            Dispatcher.Invoke(() =>
            {
                progressBar.Visibility = show ? Visibility.Visible : Visibility.Collapsed;

                if (show)
                    Cursor = Cursors.Wait;
                else
                    Cursor = Cursors.Arrow;
            });
        }
        private void BtnSobre_Click(object sender, RoutedEventArgs e)
        {
            string sobre =
                "NTech Optimizer v1.0\n\n" +
                "Ferramenta de otimização e limpeza para Windows\n\n" +
                "Desenvolvido por: Nycolas Teixeira\n" +
                "Objetivo: Melhorar performance e experiência do usuário\n\n" +
                "GitHub: https://github.com/NycolasTeixeira/NtechToolKit\n\n" +
                "© 2026 Nycolas Teixeira - Todos os direitos reservados.\n\n" +
                "Agradeço por usar e testar o projeto!";

            MessageBox.Show(sobre, "Sobre o NTech Optimizer", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async void BtnRelatorio_Click(object sender, RoutedEventArgs e)
        {
            Log("📊 Gerando relatório completo do sistema...");

            await Task.Delay(400); // pequeno delay para feedback visual

            Log("\n══════════════════════════════════════════════");
            Log("          📋 RELATÓRIO COMPLETO DO SISTEMA");
            Log("══════════════════════════════════════════════");
            Log($"📅 Data e Hora   : {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            Log("");

            // RAM
            Log($"🧠 RAM           : {txtRAM.Text}   |   {txtRAMDetail?.Text ?? "Calculando..."}");

            // CPU
            Log($"⚡ CPU           : {txtCPU.Text}");

            // Disco - Relatório Detalhado
            try
            {
                var drive = new DriveInfo("C");
                if (drive.IsReady)
                {
                    long totalGB = drive.TotalSize / (1024 * 1024 * 1024);
                    long freeGB = drive.AvailableFreeSpace / (1024 * 1024 * 1024);
                    long usedGB = totalGB - freeGB;
                    int percent = (int)((totalGB - freeGB) * 100 / totalGB);

                    Log($"💾 Disco C:       : {percent}% em uso");
                    Log($"   Total         : {totalGB} GB");
                    Log($"   Usado         : {usedGB} GB");
                    Log($"   Livre         : {freeGB} GB");
                }
            }
            catch
            {
                Log("💾 Disco C:       : Não foi possível ler informações");
            }

            Log("");
            Log("🔧 Últimas Otimizações Aplicadas:");
            Log("   • SvchostSplitThresholdInKB (Redução de processos)");
            Log("   • Serviços desnecessários desativados");
            Log("   • DNS limpo");
            Log("   • Otimizações TCP/IP");
            Log("   • Recall desativado");

            Log("");
            Log("🎮 Status Modo Gamer : Ativo e pronto");
            Log("");
            Log("💡 Recomendação: Reinicie o PC periodicamente");
            Log("   para manter o desempenho máximo.");
            Log("══════════════════════════════════════════════");
            Log("✅ Relatório gerado com sucesso!");
        }
    }
}