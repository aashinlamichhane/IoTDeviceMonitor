# IoTDeviceMonitor

CET2007 assignment - a console application in C# for managing the IoT devices on a network (sensors, cameras and routers).

The admin can add devices, update their status, search and sort them, and export a health report. Devices are saved to a JSON file and every action is written to a log file.

This project is still in progress.

## Built with

- C# and .NET 10
- Visual Studio 2026
- System.Text.Json for saving and loading data

## How to run

1. Clone the repo or download it as a ZIP.
2. Open IoTDeviceMonitor.sln in Visual Studio 2026.
3. Press F5 to build and run.

The app keeps its data files in the IoTDeviceMonitor/Data folder:

- data.json - the saved devices
- logs.txt - a log of actions and errors

## Project structure

Inside the IoTDeviceMonitor project folder:

- Models - the Device base class, Sensor, Camera, Router, the enums and the custom exceptions
- Interfaces - IRepository, ILogger, IDataStorage, ISortStrategy and IDeviceObserver
- Services - DeviceRepository and JsonDataStorage
- Utilities - FileLogger, InputValidator and DeviceFactory

The docs folder has the UML diagrams as draw.io files.

## Progress

Done so far:

- Device classes, enums and custom exceptions
- Interfaces
- Repository, JSON storage and file logger
- Input validation and device factory

Still to do:

- Searching and sorting
- Device service and status alerts
- Health report export
- Console menu
- Unit tests