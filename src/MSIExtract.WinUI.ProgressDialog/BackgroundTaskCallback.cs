// Copyright (c) William Kent. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

namespace MSIExtract.ProgressDialogs;

/// <summary>
/// Represents the entry point of a <see cref="ProgressDialog"/>'s background task.
/// </summary>
/// <param name="reportProgress">
/// A <see cref="ReportProgressCallback"/> that can be used to report feedback to the UI.
/// </param>
/// <param name="cancellationToken">
/// A <see cref="CancellationToken"/> that can be used to check if the operation has been cancelled by the user.
/// </param>
public delegate void BackgroundTaskCallback(ReportProgressCallback reportProgress, CancellationToken cancellationToken);
