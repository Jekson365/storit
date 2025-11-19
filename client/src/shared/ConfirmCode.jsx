import React, { useEffect, useState } from "react";
import Button from "@mui/material/Button";
import TextField from "@mui/material/TextField";
import Dialog from "@mui/material/Dialog";
import DialogActions from "@mui/material/DialogActions";
import DialogContent from "@mui/material/DialogContent";
import DialogContentText from "@mui/material/DialogContentText";
import DialogTitle from "@mui/material/DialogTitle";
import { useVerificaiton } from "../pages/hooks/auth/useVerification";
import MessageBox from "./errors/MessageBox";

function ConfirmCode({open,setOpen,data}) {
  console.log(data)
    const [code,setCode] =  useState(null)
    const [message,setMessage] = useState(null)
    const {verify} = useVerificaiton();
  const handleClose = () => {
    setOpen(false);
  };

  const handleSubmit = async (event) => {
    event.preventDefault();
    const result = await verify({email: data.email,code: code,data: {}})
    console.log(result)
    if (result) {
        setMessage(result.result)
        window.location.href = "/login"
    }
    else {
        setMessage(result.result)
    }

    console.log(message)
  };
  return (
    <React.Fragment>
        
      <Dialog open={open} onClose={handleClose}>
        {message && <MessageBox status={message.status} message={message.message}/>}
        <DialogTitle>ვერიფიკაცია</DialogTitle>
        <DialogContent>
          <DialogContentText>
            იხილეთ გამოგზანვილი კოდი ელ-ფოსტაზე : {data && data.email}
          </DialogContentText>
          <form onSubmit={handleSubmit} id="subscription-form">
            <TextField
              autoFocus
              required
              margin="dense"
              id="name"
              name="code"
              label="კოდი"
              onChange={(e)=>setCode(e.target.value) }
              fullWidth
              variant="standard"
            />
          </form>
        </DialogContent>
        <DialogActions>
          <button type="submit" form="subscription-form"
          
          className="custom-button" style={{width:"150px",fontSize:"14px"}}>
            დადასტურება
          </button>
        </DialogActions>
      </Dialog>
    </React.Fragment>
  );
}

export default ConfirmCode;
