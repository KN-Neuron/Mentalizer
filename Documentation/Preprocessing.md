
# Preprocessing Module Documentation

This documentation describes the preprocessing module implemented for data handling in Unity, which involves filtering, Fourier transforms, and notch filtering using Python's MNE library.

#### Table of Contents
- [Preprocessing Module Documentation](#preprocessing-module-documentation)
      - [Table of Contents](#table-of-contents)
    - [Overview](#overview)
    - [Preprocessing Types](#preprocessing-types)
    - [PPEffect Class](#ppeffect-class)
      - [Example:](#example)
    - [PreprocessingPipeline Class](#preprocessingpipeline-class)
      - [Key Methods:](#key-methods)
      - [Example:](#example-1)
    - [Specific Preprocessing Effects](#specific-preprocessing-effects)
      - [FFTMagnitudeEffect](#fftmagnitudeeffect)
      - [Example:](#example-2)
      - [FilterEffect](#filtereffect)
      - [Example:](#example-3)
      - [NotchFilterEffect](#notchfiltereffect)
      - [Example:](#example-4)
    - [PreprocessingConfig ScriptableObject](#preprocessingconfig-scriptableobject)
      - [Example:](#example-5)
    - [PreprocessingConfigEditor](#preprocessingconfigeditor)
      - [Key Features:](#key-features)
      - [Visual Overview](#visual-overview)
    - [Conclusion](#conclusion)

---

### Overview

The preprocessing module allows users to define and apply a sequence of data preprocessing operations to incoming data streams. The operations include filters, notch filters, and FFT-based magnitude computation. This module is designed to work within Unity, leveraging Python for numerical operations.

---

### Preprocessing Types

The preprocessing types are defined using an enum in Unity:

```csharp
public enum PreprocessingType
{
    Filter,
    NotchFilter,
    FFTMagnitude
}
```

These types correspond to different kinds of preprocessing operations that can be applied to the data.

---

### PPEffect Class

The `PPEffect` class serves as a base class for all preprocessing effects. It contains the following key members:

- **preprocessingType**: Specifies the type of preprocessing (e.g., Filter, NotchFilter, FFTMagnitude).
- **outputData**: A list to store the processed output data.
- **inputDataColumnStates**: Indicates which data columns are active for processing.
- **preprocessingMethod**: A delegate that points to the specific method used to preprocess the data.

#### Example:

To create a custom preprocessing effect, you would inherit from `PPEffect` and define the specific processing logic. For instance, if you want to implement a custom smoothing filter, you might do the following:

```csharp
public class SmoothingEffect : PPEffect
{
    public SmoothingEffect()
    {
        preprocessingType = PreprocessingType.Filter;
        preprocessingMethod = SmoothData;
    }

    private dynamic SmoothData(dynamic data, dynamic options)
    {
        // Custom smoothing logic here
        return smoothedData;
    }
}
```

This example demonstrates how to create a new type of effect (a smoothing filter) by extending the `PPEffect` class and assigning a custom method to `preprocessingMethod`.

---

### PreprocessingPipeline Class

The `PreprocessingPipeline` class represents a sequence of `PPEffect` operations applied to data as it is received. It is responsible for managing the order of operations and handling the event-driven data processing.

#### Key Methods:

- **ProcessData**: Processes the data by applying each `PPEffect` in sequence.
- **OnDataReceived**: Callback for handling incoming data events.

#### Example:

Suppose you have a sequence of effects you want to apply to incoming data. You can set up a pipeline like this:

```csharp
public void SetupAndProcessPipeline()
{
    // Create a new preprocessing pipeline
    PreprocessingPipeline pipeline = new PreprocessingPipeline();

    // Add a filter effect
    FilterEffect filter = new FilterEffect();
    filter.lowFreq = 0.1f;
    filter.highFreq = 30f;
    pipeline.ppEffects.Add(filter);

    // Add an FFT magnitude effect
    FFTMagnitudeEffect fft = new FFTMagnitudeEffect();
    pipeline.ppEffects.Add(fft);

    // Process some sample data
    List<float[]> sampleData = GetSampleData();
    pipeline.ProcessData(sampleData);

    // The data is now processed and stored in the pipeline
}
```

This example shows how to set up a `PreprocessingPipeline` with multiple effects and process data through it.

---

### Specific Preprocessing Effects

#### FFTMagnitudeEffect

The `FFTMagnitudeEffect` class applies a Fast Fourier Transform (FFT) to the data and returns the magnitude of the resulting frequency components.

#### Example:

To use the `FFTMagnitudeEffect`, you would add it to a pipeline and process your data as follows:

```csharp
public void ApplyFFTMagnitude()
{
    // Create an FFT magnitude effect
    FFTMagnitudeEffect fftEffect = new FFTMagnitudeEffect();

    // Create a pipeline and add the effect
    PreprocessingPipeline pipeline = new PreprocessingPipeline();
    pipeline.ppEffects.Add(fftEffect);

    // Process your data
    List<float[]> sampleData = GetSampleData();
    pipeline.ProcessData(sampleData);

    // Access the processed output
    var fftOutput = fftEffect.outputData;
}
```

This example demonstrates how to apply the FFT magnitude effect to a set of data within a pipeline.

#### FilterEffect

The `FilterEffect` class applies a bandpass filter to the data using the MNE library.

#### Example:

You can apply a filter effect like this:

```csharp
public void ApplyBandpassFilter()
{
    // Create a filter effect
    FilterEffect filterEffect = new FilterEffect();
    filterEffect.lowFreq = 0.5f;
    filterEffect.highFreq = 40f;
    filterEffect.sfreq = 256f;

    // Create a pipeline and add the effect
    PreprocessingPipeline pipeline = new PreprocessingPipeline();
    pipeline.ppEffects.Add(filterEffect);

    // Process your data
    List<float[]> sampleData = GetSampleData();
    pipeline.ProcessData(sampleData);

    // The filtered data is now in filterEffect.outputData
}
```

This example shows how to use the `FilterEffect` to apply a bandpass filter to data.

#### NotchFilterEffect

The `NotchFilterEffect` class applies a notch filter to remove powerline noise at a specified frequency.

#### Example:

To remove 50Hz noise from your data using a notch filter, you can do the following:

```csharp
public void ApplyNotchFilter()
{
    // Create a notch filter effect
    NotchFilterEffect notchEffect = new NotchFilterEffect();
    notchEffect.notchFreq = 50f;
    notchEffect.sfreq = 256f;

    // Create a pipeline and add the effect
    PreprocessingPipeline pipeline = new PreprocessingPipeline();
    pipeline.ppEffects.Add(notchEffect);

    // Process your data
    List<float[]> sampleData = GetSampleData();
    pipeline.ProcessData(sampleData);

    // The cleaned data is now in notchEffect.outputData
}
```

This example shows how to use the `NotchFilterEffect` to remove powerline noise from data.

---

### PreprocessingConfig ScriptableObject

The `PreprocessingConfig` class is a `ScriptableObject` that stores a list of `PreprocessingPipeline` objects. This allows for easy configuration and persistence of preprocessing pipelines.

#### Example:

To create and configure a `PreprocessingConfig` asset in Unity:

```csharp
public void CreatePreprocessingConfig()
{
    // Create a new ScriptableObject
    PreprocessingConfig config = ScriptableObject.CreateInstance<PreprocessingConfig>();

    // Configure pipelines
    PreprocessingPipeline pipeline = new PreprocessingPipeline();
    pipeline.ppEffects.Add(new FilterEffect() { lowFreq = 1f, highFreq = 30f, sfreq = 256f });
    config.preprocessingPipelines.Add(pipeline);

    // Save as an asset
    AssetDatabase.CreateAsset(config, "Assets/PreprocessingConfig.asset");
    AssetDatabase.SaveAssets();
}
```

This example demonstrates how to create a `PreprocessingConfig` and add a preprocessing pipeline to it.

---

### PreprocessingConfigEditor

The `PreprocessingConfigEditor` class is a custom Unity editor for managing the `PreprocessingConfig` ScriptableObject. It provides a user interface for adding, removing, and editing preprocessing pipelines and effects.

#### Key Features:
- **Add/Remove Pipelines**: Users can dynamically add or remove preprocessing pipelines.
- **Reorderable Lists**: Each pipeline's list of `PPEffect` objects is managed via a reorderable list, making it easy to adjust the order and configuration of preprocessing steps.

#### Visual Overview

Here is a screenshot showing the Preprocessing Config Editor in action:

![Preprocessing Config Editor](img/preprocessingEditor.png)

---

### Conclusion

This preprocessing module provides a flexible and extensible framework for applying various data preprocessing techniques in Unity. By leveraging Python and the MNE library, it allows for advanced signal processing capabilities to be easily integrated into a Unity-based project.

---
