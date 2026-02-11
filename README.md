# NTT DATA PAYMENT SERVICES INDIA – ASP.NET (VB.NET) Integration Guide

## Introduction
This document provides a polished example of how to integrate the NTT DATA Payment Gateway into your ASP.NET (Visual Basic) application. 
It outlines the required components, project structure, and key integration steps.

## Prerequisites
- .NET Framework 4.7.2

## Project Structure
The project includes the following files and folders:

- App_Code – Contains POJO.vb, which defines the required entity classes.
- request.aspx – Sample page used to display the token and initiate the checkout process.
- request.aspx.vb – Contains logic for initiating payment requests, generating tokens, and handling encryption functionality.
- res.aspx – Sample page used to display the response received after payment processing.
- res.aspx.vb – Contains logic for capturing payment responses and performing decryption.

## Integration Steps
1. Ensure that NET Framework 4.7.2 is installed.
2. Add/import all the required namespaces into the page.
3. Copy the provided integration code and paste it into your .vb file at the desired event, such as Page Load or a Button Click event.
4. Modify the request parameters and update the encryption/decryption keys as required.
5. Update both the UAT and Production CDN links in your project.
6. Copy the JavaScript code from request.aspx and paste it into your corresponding .aspx page.

