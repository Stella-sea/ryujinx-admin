namespace Ryujinx.Horizon.Sdk.Btm
{
    enum BtmResult
    {
        ModuleId = 143,
        ErrorCodeShift = 9,

        Success = 0,

        ResultFailureLowLayerGeneral = (201 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorMultipleConnection = (251 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorOverConnection = (252 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorUnHandledCoreEvent = (253 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorUnHandledHidEvent = (254 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorUnHandledApiId = (255 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorTimeOut = (256 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorQueueFull = (257 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorInvalidTsi = (258 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorInvalidUsecase = (259 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorInvalidOperationOnSleep = (260 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorFaultyDesign = (261 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorTimeoutDisablePageScan = (262 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorTimeoutDisconnectAllDevices = (263 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorTimeoutDisconnectDevice = (264 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorRecoveryPrecondition = (269 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorTimeoutWaitForLlrFinish = (271 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorTimeoutBleConfigScanFilterCondition = (272 << ErrorCodeShift) | ModuleId,
        ResultInternalErrorTimeoutBleDisconnectAllDevices = (273 << ErrorCodeShift) | ModuleId,
    }
}
