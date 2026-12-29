using System;
using Newtonsoft.Json;
using WinResizer.Configuration;

namespace WinResizer.Base
{
    public static class ConfigUtils
    {
        public static bool Load(string? configPath, Action<string>? onError)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(configPath))
                {
                    ConfigFactory.InitializePortablePath();
                    ConfigFactory.Load();
                }
                else
                {
                    ConfigFactory.LoadExplicit(configPath!);
                }

                return true;
            }
            catch (ConfigurationReadException exception)
            {
                onError?.Invoke($"无法从 <{exception.Path}> 读取配置文件。");
                return false;
            }
            catch (JsonReaderException exception)
            {
                onError?.Invoke($"来自 <{configPath ?? ConfigFactory.ConfigPath}> 的配置 JSON 无效：{exception.Message}");
                return false;
            }
            catch (JsonSerializationException exception)
            {
                onError?.Invoke($"来自 <{configPath ?? ConfigFactory.ConfigPath}> 的配置数据无效：{exception.Message}");
                return false;
            }
            catch (ConfigurationPersistenceException exception)
            {
                onError?.Invoke($"无法将便携配置写入 <{exception.Path}>。请将 WinResizer 移动到可写文件夹，或修复权限。");
                return false;
            }
            catch (Exception exception)
            {
                onError?.Invoke($"配置操作失败：{exception.Message}");
                return false;
            }
        }
    }
}
