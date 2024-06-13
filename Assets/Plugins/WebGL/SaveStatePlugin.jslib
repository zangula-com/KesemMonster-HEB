var CetWebGLPlugin = {
	AS3_GetUserData: function(callBackGameObject, callBackFunction, fileName)
	{
		getS3File(Pointer_stringify(callBackGameObject), Pointer_stringify(callBackFunction), Pointer_stringify(fileName));
	},
	AS3_SetUserData: function(callBackGameObject, callBackFunction, fileName, content)
	{
		setS3File(Pointer_stringify(callBackGameObject), Pointer_stringify(callBackFunction), Pointer_stringify(fileName), Pointer_stringify(content));
	}
};
mergeInto(LibraryManager.library, CetWebGLPlugin);
