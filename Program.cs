//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using Amazon;
using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using Amazon.SQS;
using Amazon.SQS.Model;
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Title = "AWS SQS Example";
        Console.BackgroundColor = ConsoleColor.DarkBlue;
        Console.WriteLine("AWS SQS Example");

        // Need to set environment variables for AWS credentials
        SetEnvoronment();

        try
        {
            var region = RegionEndpoint.USEast1; // Change to your desired region
            var sqsClient = new AmazonSQSClient(region);
            var snsClient = new AmazonSimpleNotificationServiceClient(region);
            // Create SQS Queue
            var queueResponse = sqsClient.CreateQueueAsync(new CreateQueueRequest
            {
                QueueName = "Lax_SQSTestQueue"
            }).Result;
            var queueUrl = queueResponse.QueueUrl;
            Console.WriteLine($"Created SQS Queue: {queueUrl}");
            // Create SNS Topic
            var topicResponse = snsClient.CreateTopicAsync(new CreateTopicRequest
            {
                Name = "Lax_SQSTestQueue"
            }).Result;
            var topicArn = topicResponse.TopicArn;
            Console.WriteLine($"Created SNS Topic: {topicArn}");
            // Subscribe SQS Queue to SNS Topic
            var subscribeResponse = snsClient.SubscribeAsync(new SubscribeRequest
            {
                TopicArn = topicArn,
                Protocol = "sqs",
                Endpoint = queueUrl
            }).Result;
            Console.WriteLine($"Subscribed SQS Queue to SNS Topic: {subscribeResponse.SubscriptionArn}");

        }
        catch (Exception ex)
        {
            Console.BackgroundColor = ConsoleColor.Red;
           
            Console.WriteLine($"An error occurred: {ex.Message}");
        }

    }

    public static void SetEnvoronment()
    {
        // Replace "YOUR_ACCESS_KEY_ID", "YOUR_SECRET_ACCESS_KEY", and "YOUR_SESSION_TOKEN"
        // with your actual credentials.
        string accessKeyId = "YOUR_ACCESS_KEY_ID";
        string secretAccessKey = "YOUR_SECRET_ACCESS_KEY";
        string sessionToken = "YOUR_SESSION_TOKEN"; // Only needed for temporary credentials

        // Set the environment variables for the current process
        Environment.SetEnvironmentVariable("AWS_ACCESS_KEY_ID", accessKeyId, EnvironmentVariableTarget.Process);
        Environment.SetEnvironmentVariable("AWS_SECRET_ACCESS_KEY", secretAccessKey, EnvironmentVariableTarget.Process);

        if (!string.IsNullOrEmpty(sessionToken))
        {
            Environment.SetEnvironmentVariable("AWS_SESSION_TOKEN", sessionToken, EnvironmentVariableTarget.Process);
        }

        Console.WriteLine("AWS environment variables set successfully.");
    }
}