# Bore no more Project Documentation

## Overview
"Bore no more" is a project that focuses on enhancing user experience by leveraging subconscious feedback. The aim is to create a solution that dynamically adapts software to the user's state, ensuring continuous engagement and personalized interaction.

## Application Flow

- The data is acquired from the EEG device,
- Data then passes to the Preprocessing Module (PreprocesM),
- The preprocessed data is sent to the Classifier Module (ClassifierM),
- Finally, the classified data is used by the Game Module (GameM).

## User Flow
*(Leave empty for now)*

## Coding Convention
- PascalCase for public methods
- _camelCase for private methods and properties
- camelCase for public properties and local variables
- UPPER_CASE for constants
- All interfaces start with `I`, like `IDevice`
- Every new script, class etc. needs to be contained in respective namespace based on the folder structure

## Technical Details
### Device Interface Module (DeviceM)
- Allows for connection, disconnection, and reconnection of different devices.
- Manages states and connects with the UI to enable users to perform actions and inform them about the current connection status.
- Continuously collects and streams data.

### Data Bus Module (DataBusM)
- Acts as a communication hub, notifying registered modules when data is available.
- Listener registration allows modules to register or unregister as listeners to receice data updates from DataBus.
- Data notification for now works as notyfying all listners about data flushed by Streamer.
- Each module binds to the DataBus during initialization ot receive data notifications.

### Preprocessing Module (PreprocesM)
- Enables the application of different preprocessing methods.
- Includes the ability to perform these actions in a predefined queue and supports multiple data preprocessing flows for different needs.
- Allows data to pass through without alteration if required.
- Outputs data accommodating different selections, probably by naming columns for easier setting in scriptable objects.

### Classifier Module (ClassifierM)
- Integrates classifiers saved in ONNX format.
- Allows selection of input for classifiers and usage of multiple models at once with different data inputs/outputs.
- Supports naming outputs for easier identification by developers.

### Game Integration Module (GameM)
- Implements gameplay-related functions, such as event creation and notification handling.
- Provides access to the most recent data.

### BNMManager (BNMM)
- Composed of the mentioned modules: DeviceM, PreprocesM, ClassifierM, and GameM.
- Uses scriptable objects for a no-code setup for developers.
- Singleton pattern for managing the BNMManager.
