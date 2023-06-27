//---------------------------------------------------------------------------
// MLProtect_MFormatsSDK.cs : Personal protection code for the Medialooks License system
//---------------------------------------------------------------------------
// Copyright (c) 2018, Medialooks Soft
// www.medialooks.com (dev@medialooks.com)
//
// Authors: Medialooks Team
// Version: 3.0.0.0
//
//---------------------------------------------------------------------------
// CONFIDENTIAL INFORMATION
//
// This file is Intellectual Property (IP) of Medialooks Soft and is
// strictly confidential. You can gain access to this file only if you
// sign a License Agreement and a Non-Disclosure Agreement (NDA) with
// Medialooks Soft. If you had not signed any of these documents, please
// contact <dev@medialooks.com> immediately.
//
//---------------------------------------------------------------------------
// Usage:
//
// 1. Add the reference to MLProxy.dll (located in the SDK /bin folder) in your C# project
//
// 2. Add this file to the project
//
// 3. Call MFormatsSDKLic.IntializeProtection() method before creating any Medialooks 
//    objects (for e.g. in Form_Load event handler)
//
// 4. Compile the project
//
// IMPORTANT: If you have several Medialooks products, don't forget to initialize
//            protection for all of them. For e.g.
//
//            MPlatformSDKLic.IntializeProtection();
//            DecoderlibLic.IntializeProtection();
//            etc.

using System;

public class MFormatsSDKLic
{
    private static MLPROXYLib.CoMLProxyClass m_objMLProxy;
    private static string strLicInfo = @"[MediaLooks]
License.ProductName=MFormats SDK
License.IssuedTo=Keyi Development
License.CompanyID=13365
License.UUID={A76845C6-EE27-4B57-99DF-2B60AE97EECE}
License.Key={E07A3E2F-4EDC-203B-D81F-BDE2CCC33474}
License.Name=MFormats Module
License.UpdateExpirationDate=January 7, 2022
License.Edition=io_prof Professional gpu_h264 gpu_pipeline
License.AllowedModule=*.*
License.Signature=2761CC21DC23F4754E60087E399DCDFF657A2667FB3997F0F006F07C68314F33BEF0B7FB5E8C7302C86E69BC5881EA2BC5BA102359CE3464DA26034134AE12CC9E1B44EDAEFAC4AF0A5252E4B89834759FD5ED1D6337912DA840DD74D44E1E91858BFC66B1153B68BED134BBDF88BBDDE2B5CBA14FA8A49006DD296C22490347

[MediaLooks]
License.ProductName=MFormats SDK
License.IssuedTo=Keyi Development
License.CompanyID=13365
License.UUID={3D1FEC02-ACF0-4479-9FFF-94ACC15094F1}
License.Key={5121AA7B-7BB7-3D56-2A7F-F1C285266D9C}
License.Name=MFRenderer Module
License.UpdateExpirationDate=January 7, 2022
License.Edition=io_prof Professional gpu_h264 gpu_pipeline
License.AllowedModule=*.*
License.Signature=A55B3234E3737F752ACE9EB59C0B4A9FC3F1CE306E7BF8217FE4993FFAC163D536FDD74BDC88F7253DB8FE8F79F0ED1FF75B58EE397354A87AAE1689C2452C2C61F6A1D6476576D491722CE61E41E4B38F2DE9DFC111DD527A9A6B0DF706D39925D60F8318FBB85ED61C972FEF25BD147ACC1E3B3D310189AAC6AE6020F1CD0A

[MediaLooks]
License.ProductName=MFormats SDK
License.IssuedTo=Keyi Development
License.CompanyID=13365
License.UUID={401BA5AC-2F65-411D-AF98-B7AA013F8560}
License.Key={C42384EA-B623-1880-7D93-CCAAE6CA7E80}
License.Name=MFReader Module
License.UpdateExpirationDate=January 7, 2022
License.Edition=io_prof Professional gpu_h264 gpu_pipeline
License.AllowedModule=*.*
License.Signature=AA1BBBEABC5D15F93F0F177E5A3DCC9DAC5453D3342811EF0F5BBC4C3A71E1C43653FFFAE897B5651EE8C67B9D116F20E6FD90EA8B2AA945AAD49002E2A5F9E29A72D66D4E5B9D4E1D4448D5F41C9E991AA9335FE4E3D763E7BF3F799FEC04B572A1642B1DBE7F942B3B35E631185F600A180E8C98943B3A4358EA84C1364F71

[MediaLooks]
License.ProductName=MFormats SDK
License.IssuedTo=Keyi Development
License.CompanyID=13365
License.UUID={D5D0D480-F916-4F07-94CB-04F2FDE36B93}
License.Key={B8B96459-D290-FCCE-FD19-47BAC0C327FD}
License.Name=MFWriter Module
License.UpdateExpirationDate=January 7, 2022
License.Edition=io_prof Professional gpu_h264 gpu_pipeline
License.AllowedModule=*.*
License.Signature=8D23F9EE71A74678FA48EE34135DF7AFD15464CC61C81940A442D269EF4C26E31103238597962BE2A740D2D2EEFE535DCCB63367D2A64DDA9B42AF23C6D87F110EBC62DB261D84F5D512227592FEA3563C353428464CA1EA7AFAD7E069B054118FF2D2C11B79747130F61281B0F21F5C7999202C1EE6C61DD9B27EFFAB1ECBBF

[MediaLooks]
License.ProductName=MFormats SDK
License.IssuedTo=Keyi Development
License.CompanyID=13365
License.UUID={AB683B04-B72D-406B-A75A-A655DF8402D5}
License.Key={3E50F7A6-B7AE-2794-E7B1-3CF741165F0E}
License.Name=Delay internal module
License.UpdateExpirationDate=January 7, 2022
License.Edition=io_prof Professional gpu_h264 gpu_pipeline
License.AllowedModule=*.*
License.Signature=CCD9EAE8EEA352E7DF779DF4B44FE870597D7BC61EA7F0773DAF2AB998B0A10388EFFF72B8A4B40529504BDC0B44D1C7388782C19274F03B48448258678F5533526C3FB0E975EDC1303D6A8AB3BF42450E9AAE4905907C34AB98CC84621A6104CBCD9A841AF77872355FACA8CB423979B6C3BF5D846759A9C4D6E95475FB3A72

[MediaLooks]
License.ProductName=MFormats SDK
License.IssuedTo=Keyi Development
License.CompanyID=13365
License.UUID={7F50C034-E486-4D2A-B362-D46D24CD7FE5}
License.Key={B7E7F88D-ECC2-EA19-A853-EE7F77F9CCD3}
License.Name=MWebRTC module
License.UpdateExpirationDate=January 7, 2022
License.Edition=Standard gpu_h264 gpu_pipeline
License.AllowedModule=*.*
License.Signature=6084565FE9D988FD995755D36BCAFC58F33A97CAB5A4E29F42EF105F160B000D69E30D94CBD03A45A49D81CCAF077D612A77332B78C7C90DDD63D1C8EC5427EFC9ACB2E49216ACB47A69C3AC9DB9B64A3B87C969C75ED2E5B53133A910E80A7CB67C0FA64E67B7FE902EDC58E00C77B565496A4F83EFE6883356D753579D74B0

[MediaLooks]
License.ProductName=MFormats SDK
License.IssuedTo=Keyi Development
License.CompanyID=13365
License.UUID={22C93C6F-776F-440A-852B-F306B2A31315}
License.Key={EDE8E005-C7B3-7208-C5BD-B1A1E415FAF1}
License.Name=Medialooks DXGI Screen Capture
License.UpdateExpirationDate=January 7, 2022
License.Edition=Standard
License.AllowedModule=*.*
License.Signature=04BC86B7ED8841D9241A8A04B9BB3111523FFBFB7BF8D7F82654D32F6C144D29004C49FDF3DDEF21E78B9495F92328AE40E642208106330F9668D09ED640CB52A467A68562CFCC325077CAB4AD76077D23E9E4413B1CE3950F45F179AD2DA5922ECE733130359622ED9D836D5E324A64020F686508BF618468F6F0AE42526D7C

";

    //License initialization
    public static void IntializeProtection()
    {
        if (m_objMLProxy == null)
        {
            // Create MLProxy object 
            m_objMLProxy = new MLPROXYLib.CoMLProxyClass();
            m_objMLProxy.PutString(strLicInfo);
        }
        UpdatePersonalProtection();
    }

    private static void UpdatePersonalProtection()
    {
        ////////////////////////////////////////////////////////////////////////
        // MediaLooks License secret key
        // Issued to: Keyi Development
        const long _Q1_ = 38817299;
        const long _P1_ = 49351891;
        const long _Q2_ = 55424287;
        const long _P2_ = 40899101;

        try
        {

            int nFirst = 0;
            int nSecond = 0;
            m_objMLProxy.GetData(out nFirst, out nSecond);

            // Calculate First * Q1 mod P1
            long llFirst = (long)nFirst * _Q1_ % _P1_;
            // Calculate Second * Q2 mod P2
            long llSecond = (long)nSecond * _Q2_ % _P2_;

            uint uRes = SummBits((uint)(llFirst + llSecond));

            // Calculate check value
            long llCheck = (long)(nFirst - 29) * (nFirst - 23) % nSecond;
            // Calculate return value
            int nRand = new Random().Next(0x7FFF);
            int nValue = (int)llCheck + (int)nRand * (uRes > 0 ? 1 : -1);

            m_objMLProxy.SetData(nFirst, nSecond, (int)llCheck, nValue);

        }
        catch (System.Exception) { }

    }

    private static uint SummBits(uint _nValue)
    {
        uint nRes = 0;
        while (_nValue > 0)
        {
            nRes += (_nValue & 1);
            _nValue >>= 1;
        }

        return nRes % 2;
    }
}