# What is it

这是一个用于扫描串口设备的工具。它可以识别串口设备，并提供基本的串口通信功能。

---

This is a tool for scanning serial port devices. It can identify serial port devices and provide basic serial communication functionality.

## 2026.6.30

阶段功能实现

在运行的时候，可以扫描到当前系统中可用的串口设备，并显示它们的名称和端口号。

但现在只有一次，并不能实时更新，但这不在现阶段的目标中。

在运行前，配置环境需要通过“管理NuGet包”中安装下载

- System.Management

- Microsoft.Windows.Compatibility

这两个依赖项目

---

Phase feature implementation

During runtime, it can scan for available serial port devices in the current system and display their names and port numbers.

However, it currently only scans once and does not support real-time updates — but this is not within the scope of the current phase.

Before running, the environment needs to be configured by installing the following dependencies via "Manage NuGet Packages":

- System.Management

- Microsoft.Windows.Compatibility