// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace MSIExtract.ProgressDialogs;

/// <summary>
/// Represents a callback that can be used to display progress in a <see cref="ProgressDialog"/>'s UI.
/// </summary>
/// <param name="currentProgress">
/// The current value for the progress bar.
/// </param>
/// <param name="maximumProgress">
/// The maximum value for the progress bar.
/// </param>
/// <param name="statusText">
/// Text to display below the progress bar.
/// </param>
public delegate void ReportProgressCallback(int currentProgress, int maximumProgress, string? statusText = null);
