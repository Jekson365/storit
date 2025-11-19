import React, { useState } from "react";
import { Modal, Box, Stack } from "@mui/material";
import CloseIcon from "@mui/icons-material/Close";
import MessageBox from "../errors/MessageBox";
import { useCreateImage } from "../../pages/hooks/images/useCreateImage";

function NewImage({ open, setOpen }) {
  const handleClose = () => setOpen(false);
  const Guid = location.href.split("/")[4];
  const { createImage, result, loading } = useCreateImage();
  const [files, setFiles] = useState([]);  // changed from single file to array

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

  const handleFileChange = (e) => {
    // convert FileList to Array for easier handling
    setFiles(Array.from(e.target.files));
  };

  const handleSubmit = async () => {
    console.log(files)
    if (!files.length) return alert("Please select at least one image");
    try {
      // Pass array of files
      await createImage(Guid, files);
      handleClose();
    } catch (err) {
      alert("Failed to upload image");
    }
  };

  return (
    <Modal open={open} onClose={handleClose}>
      <Box sx={style}>
        <Stack direction="column" gap="10px">
          {result && (
            <MessageBox
              status={result.status}
              message="მონაცემები შენახულია"
            />
          )}
          <Stack
            direction="row"
            justifyContent="space-between"
            alignItems="flex-start"
          >
            <div className="header-title">ახალი ფოტო</div>
            <div onClick={handleClose}>
              <CloseIcon className="icon" />
            </div>
          </Stack>

          <input
            type="file"
            accept="image/*"
            multiple           // allow multiple file selection
            onChange={handleFileChange}
            className="custom-input"
          />

          <button
            className="custom-button"
            style={{
              width: "fit-content",
              fontSize: "16px",
              padding: "10px 15px",
            }}
            onClick={handleSubmit}
            disabled={loading}
          >
            {loading ? "Uploading..." : "შენახვა"}
          </button>
        </Stack>
      </Box>
    </Modal>
  );
}

export default NewImage;
