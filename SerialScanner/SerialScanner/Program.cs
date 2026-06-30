using System;
using System.IO.Ports;
using System.Collections.Generic;
using System.Management;  // 注意这个命名空间

namespace SerialScanner
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 串口扫描器 (.NET 10.0) ===");

            // 获取所有COM口
            string[] ports = SerialPort.GetPortNames();

            if (ports.Length == 0)
            {
                Console.WriteLine("未检测到任何COM口！请检查设备是否连接。");
            }
            else
            {
                Console.WriteLine($"检测到 {ports.Length} 个COM口：");
                foreach (string port in ports)
                {
                    string description = GetPortDescription(port);
                    Console.WriteLine($"  {port} - {description}");
                }
            }

            Console.WriteLine("\n按任意键退出...");
            Console.ReadKey();
        }

        /// <summary>
        /// 获取COM口的友好名称
        /// </summary>
        static string GetPortDescription(string portName)
        {
            try
            {
                // 使用WMI查询（仅在Windows下有效）
                // 注意：使用 using 语句确保资源释放
                using (var searcher = new ManagementObjectSearcher(
                    "SELECT * FROM Win32_PnPEntity WHERE Name LIKE '%" + portName + "%'"))
                {
                    foreach (ManagementObject device in searcher.Get())
                    {
                        // 安全地获取 Name 属性
                        object nameObj = device.GetPropertyValue("Name");
                        if (nameObj != null)
                        {
                            string? name = nameObj.ToString();
                            if (!string.IsNullOrEmpty(name))
                            {
                                // 提取设备描述（去掉 " (COMx)" 后缀）
                                int index = name.LastIndexOf($" ({portName})", StringComparison.Ordinal);
                                if (index > 0)
                                    return name.Substring(0, index);
                                return name;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // WMI查询失败时返回错误信息（但保留端口名）
                return $"WMI错误: {ex.Message}";
            }

            return "未知设备";
        }
    }
}