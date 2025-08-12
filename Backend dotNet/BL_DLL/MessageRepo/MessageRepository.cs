using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using ERP_BLL.Classes;
using Microsoft.Data.SqlClient;
using MODELS_DLL.Models.Messages;
using MODELS_DLL.Models.WorkFlow;
using Org.BouncyCastle.Bcpg.Sig;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace BL_DLL.MessageRepo
{
    public class MessageRepository
    {
        #region Prop
        private readonly SqlConnection _con;

        #endregion

        #region Ctor

        public MessageRepository()
        {
            _con = new SqlConnection(clsGeneralFunction.GetConnectionString());
        }

        #endregion

        #region Message CRUD Methods 

        public List<CFG_tblMessage> GetAllMessages(int pCompanyID)
        {
            List<CFG_tblMessage> messages = new List<CFG_tblMessage>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_tblMessage] WHERE CompanyID = @CompanyID; ";

                messages = _con.Query<CFG_tblMessage>(strQuery, new { @CompanyID = pCompanyID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                messages = new List<CFG_tblMessage>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return messages;
        }

        public List<CFG_tblMessage> GetUnreadMessages(long recipientId, int companyId)
        {
            List<CFG_tblMessage> unreadMessages = new List<CFG_tblMessage>();

            string query = @"SELECT TranID, Type, FeatureID, RefID, RefNo, Message, Recipient, Status, CompanyID
                            FROM CFG_tblMessage
                            WHERE Recipient = @Recipient AND CompanyID = @CompanyID AND Status = 'P'
                            ORDER BY TranID ASC";

            try
            {
                if (_con.State == ConnectionState.Closed)
                    _con.Open();

                unreadMessages = _con.Query<CFG_tblMessage>(query, new
                {
                    @Recipient = recipientId,
                    @CompanyID = companyId
                }).ToList();
            }
            catch (Exception)
            {
                unreadMessages = new List<CFG_tblMessage>();
            }
            finally
            {
                if (_con.State == ConnectionState.Open)
                    _con.Close();
            }

            return unreadMessages;
        }

        public List<CFG_tblMessage> GetMessagesByUserID(int pCompanyID, int pUserID)
        {
            List<CFG_tblMessage> messages = new List<CFG_tblMessage>();
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT *
                            FROM ( 
                                 SELECT * FROM [dbo].[CFG_tblMessage] WHERE Type = 'ChatMessage' AND CompanyID = @CompanyID AND Recipient = @Recipient
                               UNION ALL
                              SELECT * FROM [dbo].[CFG_tblMessage] WHERE Type = 'ChatMessage' AND CompanyID = @CompanyID AND RefID = @RefID
                          ) AS tmpTable
                        ORDER BY TranID;";

               messages = _con.Query<CFG_tblMessage>(strQuery, new { @CompanyID = pCompanyID, @Recipient = pUserID, @RefID = pUserID }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                messages = new List<CFG_tblMessage>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return messages;
        }

        public int InsertRow(CFG_tblMessage pParamModel)
        {
            int result = 0;
            string strQuery = "", pWhereClause = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"INSERT INTO [dbo].[CFG_tblMessage] (TranID, Type, FeatureID, RefID, RefNo, Message, Recipient, Status, CompanyID)
                            VALUES (@TranID, @Type, @FeatureID, @RefID, @RefNo, @Message, @Recipient, @Status, @CompanyID) 
                ";

                result = _con.Execute(strQuery, new
                {
                    @TranID = pParamModel.TranID,
                    @Type = pParamModel.Type,
                    @FeatureID = pParamModel.FeatureID,
                    @RefID = pParamModel.RefID,
                    @RefNo = pParamModel.RefNo,
                    @Message = pParamModel.Message,
                    @Recipient = pParamModel.Recipient,
                    @Status = pParamModel.Status,
                    @CompanyID = pParamModel.CompanyID
                });

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                result = 0;
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return result;
        }

        public void MarkMessagesAsRead(long recipientId, long fromUserId)
        {
            string query = @"UPDATE CFG_tblMessage SET Status = 'R' WHERE Recipient = @Recipient AND RefID = @RefID AND Status = 'P'";

            try
            {
                if (_con.State == ConnectionState.Closed)
                    _con.Open();

                _con.Execute(query, new
                {
                    @Recipient = recipientId,
                    @RefID = fromUserId
                });
            }
            catch (Exception)
            {
                // optional: log error or throw
            }
            finally
            {
                if (_con.State == ConnectionState.Open)
                    _con.Close();
            }
        }

        public List<CFG_tblMessage> GetMessagesBetweenUsers(int pCompanyID, int userId1, int userId2)
        {
            List<CFG_tblMessage> messages = new List<CFG_tblMessage>();
            string strQuery = "";
            try
            {
                if (_con.State == System.Data.ConnectionState.Closed)
                    _con.Open();

                strQuery = @$"SELECT * FROM [dbo].[CFG_tblMessage] WHERE Type = 'ChatMessage' AND CompanyID = @CompanyID
                            AND ((RefID = @UserId1 AND Recipient = @UserId2) OR (RefID = @UserId2 AND Recipient = @UserId1))
                            ORDER BY TranID;";

                messages = _con.Query<CFG_tblMessage>(strQuery, new { CompanyID = pCompanyID, UserId1 = userId1, UserId2 = userId2 }).ToList();

                _con.Close();
            }
            catch (Exception)
            {
                _con.Close();
                messages = new List<CFG_tblMessage>();
            }
            finally
            {
                if (_con.State == System.Data.ConnectionState.Open)
                    _con.Close();
            }

            return messages;
        }


        #endregion
    }
}
