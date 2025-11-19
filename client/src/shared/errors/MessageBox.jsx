import Alert from '@mui/material/Alert';
import React from 'react'

function MessageBox({status,message}) {
    return <Alert severity= {
        status >= 200 || status <= 300 ? "success" : "error"
    }>{message}</Alert>
}

export default MessageBox
