namespace FurGather.Core.Services.Images;

// Message is safe to show to the user
public class InvalidImageException(string message, Exception? inner = null) : Exception(message, inner);
