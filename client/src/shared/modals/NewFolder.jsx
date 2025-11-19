import React, { useContext, useEffect, useState } from "react";
import { Modal, Box, Button, Typography, Stack } from "@mui/material";
import { ControlContext } from "../../pages/home/Home";
import { useCreateFolder } from "../../pages/hooks/folders/useCreateFolder";
import CloseIcon from "@mui/icons-material/Close";
import MessageBox from "../errors/MessageBox";
import { useAuth } from "../../pages/hooks/auth/AuthProvider";

function NewFolder({refreshGrid}) {
  const [folderParams,setFolderParams] = useState({
    name:""
  })
  const { open, setOpen } = useContext(ControlContext);
  const {user} = useAuth();
  const {createFolder,result} = useCreateFolder();
  const handleClose = () => setOpen(false);

  useEffect(() => {}, []);

  const style = {
    position: "absolute",
    top: "50%",
    left: "50%",
    transform: "translate(-50%, -50%)",
    width: 500,
    bgcolor: "background.paper",
    borderRadius: 2,
    boxShadow: 24,
    p: 4,
    textAlign: "center",
  };

  const handleSubmit = async () => {
    const res = await createFolder({...folderParams,userId: user.id})
    setTimeout(()=> {
      if (res.status == 201) {
        setOpen(false)
        refreshGrid(user.id)
      }
    },1000)
  }

  return (
    <>
      <>
        <Modal open={open} onClose={handleClose}>
          <Box sx={style}>
            <Stack direction={"column"} gap={"10px"}>
              {result && <MessageBox status={result?.status} message={"მონაცემები შენახულია"} />}
              <Stack
                direction={"row"}
                alignItems={"flex-start"}
                justifyContent={"space-between"}
              >
                <div className="header-title">ახალი ფოლდერი</div>
                <div onClick={handleClose}>
                <CloseIcon className="icon" />
                </div>
              </Stack>
              <input type="text"
              onChange={(e)=> setFolderParams({...folderParams,name:e.target.value})}
              placeholder="სახელი" className="custom-input" />
              <button className="custom-button"
              style={{width:"fit-content",fontSize:"16px",padding:"10px 15px"}}
              onClick={handleSubmit}
              >შენახვა</button>
            </Stack>
          </Box>
        </Modal>
      </>
    </>
  );
}

export default NewFolder;
