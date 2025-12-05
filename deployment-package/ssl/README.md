# SSL Certificate Configuration

This folder contains SSL certificate files and configuration for HTTPS deployment.

## Files

- `certificate.pfx` - SSL certificate file (not included, must be provided)
- `install-certificate.ps1` - Script to install SSL certificate in IIS

## Instructions

1. Place your SSL certificate (.pfx file) in this folder
2. Update the certificate password in the deployment configuration
3. Run `install-certificate.ps1` to install the certificate

## Certificate Requirements

- Format: PFX (PKCS#12)
- Must include private key
- Must be valid for your domain
- Recommended: Wildcard certificate for flexibility

## Obtaining a Certificate

You can obtain an SSL certificate from:
- Let's Encrypt (free)
- Commercial Certificate Authorities (Comodo, DigiCert, etc.)
- Your hosting provider

## Note

For HTTP-only deployment (testing), SSL configuration is optional.
